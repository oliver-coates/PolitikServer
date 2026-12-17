using Microsoft.AspNetCore.Mvc;
using PolitikServer.Core;
using PolitikServer.TurnResolution;
using PolitikServer.Core.Serialization;
using PolitikServer.TurnResolution.Economy;

var builder = WebApplication.CreateBuilder(args);

ApplicationPaths.InitialiseDirectories(builder.Environment.ContentRootPath);

ServerConfig serverConfig = new();
try
{
    serverConfig = ServerConfigLoader.LoadOrCreate(ApplicationPaths.ServerConfigPath);
}
catch (Exception e)
{
    Console.WriteLine("Error while establishing game configuration:");
    Console.WriteLine($"{e.Message}");

    Environment.Exit(0);
}

#if DEBUG
serverConfig.ExecuteDebugChecks();
#endif

// Setup logging:
var logWriter = new LogWriter(ApplicationPaths.LogsRoot);
builder.Services.AddSingleton(logWriter);
builder.Logging.AddProvider(new TurnFileLoggerProvider(logWriter));

// Setup networking:
builder.Services.AddSingleton(serverConfig);
builder.Services.AddSingleton<LoginRateLimiter>();
builder.Services.AddSingleton<SessionStore>();
builder.Services.AddSingleton<AccountStore>();
builder.Services.AddSingleton<AccountManager>();
builder.Services.AddSingleton(new CertificateLoader(builder, serverConfig));

// Setup world:
builder.Services.AddSingleton<GameWorldValidator>();
builder.Services.AddSingleton<RecordTypeRegistry>();
builder.Services.AddSingleton<RecordLoader>();
builder.Services.AddSingleton<DefinitionLibrary>();
builder.Services.AddSingleton<EntityLibrary>();
builder.Services.AddSingleton<GameWorldCreator>();
builder.Services.AddSingleton<NationCreator>();
builder.Services.AddSingleton<TurnManager>();
builder.Services.AddSingleton<NationClaimManager>();

// Setup turn resolution:
builder.Services.AddSingleton<EconomyResolver>();
builder.Services.AddSingleton<ProvinceTurnResolver>();
builder.Services.AddSingleton<TurnResolver>();
builder.Services.AddSingleton<NationHistoryResolver>();
builder.Services.AddSingleton<PowerStatusResolver>();
builder.Services.AddSingleton<NationScoreResolver>();

// Setup turn management
builder.Services.AddSingleton<TurnState>();
builder.Services.AddSingleton<TurnProcessor>();
builder.Services.AddSingleton<TurnBackupManager>();

// Turn Scheduling:
if (serverConfig.AllowRealTimePlay)
{
    // Real time play
    builder.Services.AddSingleton<TurnRealTimePlayManager>();
}
else
{
    // Standard turn-based play
    builder.Services.AddHostedService<TurnSchedulerService>();
}

// Setup commands:
builder.Services.AddHostedService<ServerCommandService>();

// Setup additional helpers:
builder.Services.AddSingleton<ProvinceDevelopmentResolver>();

// Build the app:
var app = builder.Build();

// --- Initialise everything:
var mode = ServerInitialiser.InitialisePrimary(app);
WorldInitialiser.Initialise(app, mode);
ServerInitialiser.InitialiseSecondary(app, mode);

// This world backup is useful for running serverless on the client, but not needed for server operation
string worldJson = app.Services.GetRequiredService<DefinitionLibrary>().ToJson();
app.Services.GetRequiredService<TurnBackupManager>().MakeWorldBackup(worldJson);

// --- PUBLIC ROUTES:
// Getting content version (Game Version, Game Definition Version, etc)
app.MapGet("/server/version", ([FromServices] DefinitionLibrary definitionLibrary, [FromServices] ServerConfig config) => ServerInfo.Get(definitionLibrary, config));

app.MapPost("/account/login", 
    (HttpContext ctx, AccountLoginRequest request, [FromServices] AccountManager accountManager) => accountManager.Login(ctx, request));

app.MapPost("/account/register", 
    (HttpContext ctx, AccountRegisterRequest request, [FromServices] AccountManager accountManager) => accountManager.RegisterAccount(ctx, request));


// --- PRIVATE ROUTES:
// These require an authentication token
var authed = app.MapGroup("").AddEndpointFilter<RequireSessionFilter>();

// Getting game data:
// If we want to speed this up we could cache the below data - to prevent having to serialize every endpoint call.
authed.MapGet("/world/data", ([FromServices] DefinitionLibrary lib) => Results.Text(lib.ToJson(), "application/json"));
authed.MapGet("/gamestate/data", ([FromServices] EntityLibrary lib) => Results.Text(lib.ToJson(), "application/json"));

// Readying your nation - only allowed in real-time-play
if (serverConfig.AllowRealTimePlay)
{
    authed.MapPost("/turn/ready", async (HttpContext context,
                                    [FromServices] TurnRealTimePlayManager rtpManager,
                                    [FromServices] EntityLibrary entityLibrary,
                                    [FromServices] ServerConfig config,
                                    [FromServices] TurnProcessor turnProcessor) => await rtpManager.ReadyNation(context, entityLibrary, config, turnProcessor));

    authed.MapGet("/turn/readiness", ([FromServices] EntityLibrary entities, [FromServices] TurnRealTimePlayManager rtpManager)
                                        => rtpManager.GetReadiness(entities) );
}

authed.MapGet("/nations/unclaimed", ([FromServices] NationClaimManager claimManager) => 
                                        Results.Json(new 
                                        { 
                                            unclaimedNations = claimManager.GetAllUnclaimedNationIds() 
                                        }));

authed.MapPost("/nations/{nationId}/claim", 
    (HttpContext ctx, string nationId, [FromServices] NationClaimManager claimManager) =>
    {
        var session = ctx.GetSession();
        var result = claimManager.TryClaimNation(session.PlayerId, nationId);

        switch (result)
        {
            case NationClaimManager.ClaimAttemptResult.NationNotFound:
                return Results.NotFound($"Nation '{nationId}' does not exist.");
            
            case NationClaimManager.ClaimAttemptResult.PlayerNotFound:
                return Results.NotFound($"Player '{session.PlayerId}' does not exist.");
            
            case NationClaimManager.ClaimAttemptResult.AlreadyClaimed:
                return Results.Conflict($"This nation has already been claimed :(");
            
            case NationClaimManager.ClaimAttemptResult.ThisPlayerAlreadyHasNation:
                return Results.BadRequest($"You already control a nation.");
            
            case NationClaimManager.ClaimAttemptResult.Success:
                return Results.Accepted($"Welcome, {claimManager.GetRandomCountryLeaderTitle()}.");

            default:
                throw new Exception($"Unhanded Claim Request!");
        }
    });

authed.MapPost("/nations/{nationId}/abandon",
    (HttpContext ctx, string nationId, [FromServices] NationClaimManager claimManager) =>
    {
        var session = ctx.GetSession();
        var result = claimManager.TryAbandonNation(session.PlayerId, nationId);

        switch (result)
        {
            case NationClaimManager.AbandonAttemptResult.NationNotFound:
                return Results.NotFound($"Nation '{nationId}' does not exist.");
            
            case NationClaimManager.AbandonAttemptResult.PlayerNotFound:
                return Results.NotFound($"Player '{session.PlayerId}' does not exist.");
        
            case NationClaimManager.AbandonAttemptResult.DoesNotControlNation:
                return Results.BadRequest($"You do not control nation '{nationId}'.");
            
            case NationClaimManager.AbandonAttemptResult.Success:
                return Results.Accepted("You have abandoned your country.");
            
            default:
                throw new Exception("Unhandled abandon request.");
        }
    });

// --- End routes

app.Services.GetRequiredService<CertificateLoader>().NotifyInConsole();

app.Run();
