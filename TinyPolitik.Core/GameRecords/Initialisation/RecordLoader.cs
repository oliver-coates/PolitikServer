using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PolitikServer.Core.Serialization;

/// <summary>
/// Loads all records (Game Definitions, Game Entities, Game Requests, Game Notifications) from the game's content root, initialises libraries
/// </summary>
public class RecordLoader
{
    private enum LoadMethod
    {
        DefinitionsOnly, // Only attempts to load game definitions.
        AllRecords // Attempts to load all records, including entities.
    }


    private readonly ILogger<RecordLoader> _logger;
    private readonly DefinitionLibrary _definitionLibrary;
    private readonly EntityLibrary _entityLibrary;
    private readonly RecordTypeRegistry _typeRegistry;

    private string _entitiesJson = String.Empty;

    public RecordLoader(DefinitionLibrary definitions, EntityLibrary entities, ILogger<RecordLoader> logger, RecordTypeRegistry registry)
    {
        _definitionLibrary = definitions;
        _entityLibrary = entities;
        _logger = logger;
        _typeRegistry = registry;
    }

    public void Initialise(ServerInitialisationMode mode)
    {
        if (mode is InitialiseFromBackup backup)
        {
            _entitiesJson = backup.backupJson;

            Load(LoadMethod.AllRecords);
        }
        else if (mode is InitialiseNewWorld newWorld)
        {
            Load(LoadMethod.DefinitionsOnly);
        }
    }

    private void Load(LoadMethod method)
    {
        try
        {
            // Ensure all libraries are clear
            FlushAllLibraries();

            // Load all definition files into memory
            LoadAllDefinitions();

            // If we are loading all records, then load them:
            if (method == LoadMethod.AllRecords)
            {
                LoadAllEntities();
            }

            // Finally initialise all definitions
            DeserializeAllRecords();    
        }
        catch (Exception e)
        {
            Console.WriteLine("Error while loading game world:");
            Console.WriteLine(e);

            Environment.Exit(0);
        }
    }

    private void LoadAllDefinitions()
    {
        // Load the individual files first:
        foreach (Type definitionType in SerializationSchema.DefinitionFiles.Keys)
        {
            string path = Path.Combine(ApplicationPaths.ContentRoot, SerializationSchema.DefinitionFiles[definitionType]);
            
            LoadDefinition(path, definitionType);        
        }

        // Then load all the directories
        foreach (Type definitionType in SerializationSchema.DefinitionDirectories.Keys)
        {
            string dir = Path.Combine(ApplicationPaths.ContentRoot, SerializationSchema.DefinitionDirectories[definitionType]);

            foreach (string path in Directory.GetFiles(dir))
            {
                LoadDefinition(path, definitionType);
            }
        }
    }

    private void LoadAllEntities()
    {
        if (_entitiesJson == String.Empty)
        {
            _logger.LogError("Entities are attempting to be loaded, but no entity data has been registered.");   
            return;
        }

        JObject root = JObject.Parse(_entitiesJson);
        JsonSerializer serializer = JsonSerializer.CreateDefault();

        var entities = new List<GameEntity>();

        foreach (JProperty entityCollection in root.Properties())
        {
            if (!_typeRegistry.TryGetType<GameEntity>(entityCollection.Name, out Type entityType))
            {
                _logger.LogWarning($"Unknown entity type '{entityCollection.Name}' in save loaded entities; skipping.");
                continue;
            }

            if (entityCollection.Value is not JArray array)
            {
                _logger.LogError($"Expected an array for '{entityCollection.Name}', but found '{entityCollection.Value.Type}'; skipping.");
                continue;
            }

            foreach (JToken element in array)
            {
                entities.Add((GameEntity) element.ToObject(entityType, serializer));                
            }
        }       
    }

    private void LoadDefinition(string path, Type definitionType)
    {
        string content = File.ReadAllText(path);
        GameDefinition definition = (GameDefinition) (Newtonsoft.Json.JsonConvert.DeserializeObject(content, definitionType) ?? throw new Exception($"Could not deserialize game definition at: {path}"));
    
        _definitionLibrary.Populate(definition, definitionType);
    }

    private void FlushAllLibraries()
    {
        _definitionLibrary.Flush();
        _entityLibrary.Flush();
    }

    private void DeserializeAllRecords()
    {
        _definitionLibrary.Deserialize();
        _entityLibrary.Deserialize();
    }


}
