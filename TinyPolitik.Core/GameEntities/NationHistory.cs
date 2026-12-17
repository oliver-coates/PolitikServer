namespace PolitikServer.Core;

/// <summary>
/// History entity for a nation, tracks their history.
/// </summary>
public class NationHistory : GameEntity
{
    public readonly SerializedField<Nation> Nation;

    public readonly int TurnCreated; 

    [Newtonsoft.Json.JsonConstructor]
    public NationHistory(string UniqueIdentifier, SerializedField<Nation> Nation, int TurnCreated) : base (UniqueIdentifier)
    {
        this.Nation = Nation;
        this.TurnCreated = TurnCreated; 
    }

    public NationHistory(string UniqueIdentifier, Nation nation, int turnCreated) : base(UniqueIdentifier)
    {
        this.Nation = new(nation);
        this.TurnCreated = turnCreated;
    }

    public override string GetReadableName()
    {
        return $"History for nation '{Nation.Get()}'";
    }

    internal override void Deserialize()
    {
        Nation.Load();
    }
}