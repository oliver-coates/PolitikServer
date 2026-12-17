using PolitikServer.TurnResolution;

namespace PolitikServer.Core;

/// <summary>
/// History entity for a nation, tracks their history.
/// </summary>
public class NationHistory : GameEntity
{
    public SerializedNullableField<Nation> Nation { get; private set; }

    public readonly List<NationHistoryEntry> HistoryEntries;

    public readonly int TurnCreated; 

    [Newtonsoft.Json.JsonConstructor]
    public NationHistory(string UniqueIdentifier, SerializedNullableField<Nation> Nation, int TurnCreated, List<NationHistoryEntry> HistoryEntries) : base (UniqueIdentifier)
    {
        this.Nation = Nation;
        this.TurnCreated = TurnCreated;
        this.HistoryEntries = HistoryEntries;
    }

    public NationHistory(int turnCreated) : base(Guid.NewGuid().ToString())
    {
        this.Nation = new(null);
        this.TurnCreated = turnCreated;
        this.HistoryEntries = new();
    }

    public override string GetReadableName()
    {
        return $"History for nation '{Nation.Get()}'";
    }

    internal override void Deserialize()
    {
        Nation.Load();
    }

    internal void AddHistoryEntry(NationHistoryEntry newEntry)
    {
        HistoryEntries.Add(newEntry);
    }
}