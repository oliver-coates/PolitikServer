using PolitikServer.Core.Serialization;

namespace PolitikServer.Core;

/// <summary>
/// Static helper class which manages event calls for the initialisation of the game world.
/// </summary>
public static class WorldInitialiser
{

    public static void Initialise(WebApplication app, ServerInitialisationMode mode)
    {
        app.Services.GetRequiredService<ProvinceDevelopmentResolver>().Initialise(mode);
        
        app.Services.GetRequiredService<RecordLoader>().Initialise(mode);
        
        app.Services.GetRequiredService<GameWorldCreator>().Initialise(mode);
    }
}