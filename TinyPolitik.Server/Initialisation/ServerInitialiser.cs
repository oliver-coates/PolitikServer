using PolitikServer.Core.Serialization;

namespace PolitikServer.Core;

/// <summary>
/// Static helper class which manages event calls for the initialisation of the server.
/// </summary>
public static class ServerInitialiser
{

    public static ServerInitialisationMode InitialisePrimary(WebApplication app)
    {
        Validate(app);

        // Get the server initialisation mode:
        ServerInitialisationMode mode = GetServerInitialisationMode(app);

        // Run Primary initialisation:
        app.Services.GetRequiredService<TurnManager>().Initialise(mode);

        return mode;
    }

    private static ServerInitialisationMode GetServerInitialisationMode(WebApplication app)
    {
        ServerInitialisationMode mode;

        var backupManager = app.Services.GetRequiredService<TurnBackupManager>();

        if (backupManager.DoBackupsExist() && backupManager.TryGetLastGamestateBackup(out string json))
        {
            mode = new InitialiseFromBackup()
            {
                backupJson = json
            };

        }
        else
        {
            mode = new InitialiseNewWorld();
        }

        return mode;
    }

    public static void InitialiseSecondary(WebApplication app, ServerInitialisationMode mode)
    {
        app.Services.GetRequiredService<AccountStore>().Initialise(mode);
    }

    private static void Validate(WebApplication app)
    {
        try
        {
            app.Services.GetRequiredService<GameWorldValidator>().ValidateGameWorld();
        }
        catch (Exception e)
        {
            Console.WriteLine($"Could not locate game world file. Ensure you have a valid TinyPolitik game world located at '{ApplicationPaths.ContentRoot}'.");
            Console.WriteLine(e);

            Environment.Exit(0);
        }
    }
}

