using System.Reflection;
using Microsoft.Extensions.Logging;

namespace PolitikServer.Core.Serialization;

public class RecordTypeRegistry
{
    private Dictionary<Type, Dictionary<string, Type>> _RecordTypeNameRegistry;
    private ILogger<RecordTypeRegistry> _logger;

    public RecordTypeRegistry(ILogger<RecordTypeRegistry> logger)
    {
        _logger = logger;

        _RecordTypeNameRegistry = new()
        {
            {typeof(GameDefinition), new()},
            {typeof(GameEntity), new()},
        };

        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            RegisterTypesFromAssembly(assembly);
        }
    }


    public Type GetType<T>(string name) where T : GameRecord
    {
        return _RecordTypeNameRegistry[typeof(T)][name];
    }

    public bool TryGetType<T>(string name, out Type outType) where T : GameRecord
    {
        return _RecordTypeNameRegistry[typeof(T)].TryGetValue(name, out outType);
    }

    private void RegisterTypesFromAssembly(Assembly assembly)
    {
        Type[] types = GetAllTypesFromAssembly(assembly);

        // Loop over each type in the assembly
        foreach (Type type in types)
        {
            // Ignore if it is abstract
            if (type.IsAbstract)
            {
                continue;
            }

            // Go over each record type we are creating the registry for
            foreach (Type recordType in _RecordTypeNameRegistry.Keys)
            {
                if (recordType.IsAssignableFrom(type))
                {
                    Dictionary<string, Type> subDict = _RecordTypeNameRegistry[recordType];

                    // Ensure a dupliacate doesn't exist:
                    if (subDict.TryGetValue(type.Name, out Type? existing) && existing != type)
                    {
                        _logger.LogError($"Two GameEntity types named '{type.Name}': {existing.FullName}, {type.FullName}.");
                        continue;
                    }

                    subDict.Add(type.Name, type);
                    // Console.WriteLine($"Registered type '{type.Name}' as part of the '{recordType.Name}' type registry");
                }
            }
        }
    }

    private static Type[] GetAllTypesFromAssembly(Assembly assembly)
    {
        Type[] types;
        try
        {
            types = assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException e)
        {
            List<Type> nonNullTypes = new();
            foreach (Type? t in e.Types)
            {
                if (t != null)
                {
                    nonNullTypes.Add(t);
                }
            }
            types = nonNullTypes.ToArray();
        }

        return types;
    }
}