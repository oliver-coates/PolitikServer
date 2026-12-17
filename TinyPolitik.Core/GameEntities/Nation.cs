namespace PolitikServer.Core;

public class Nation : GameEntity
{
    public required string? playerId;
    
    // Utilised in real-time-play to determine if this player controlled nation is ready to advance the turn
    [Newtonsoft.Json.JsonIgnore] public bool isReady = false; 


    public required string nameLong;
    public required string nameShort;
    public required string colorPrimary;
    public required string colorTertiary;
    public required string noun;

    /// <summary>
    /// Keeps track of the different score elements of this nation. Not serialized (serialized in history instead).
    /// </summary>
    [Newtonsoft.Json.JsonIgnore] public required NationScore score; 

    public required SerializedList<ProvinceEntity> provincesControlled;
    public required SerializedList<ProvinceEntity> provincesOwned;
    public required SerializedField<ProvinceEntity> capitalProvince;

    public readonly SerializedField<NationalEconomy> economy;
    public readonly SerializedField<NationHistory> history;


    [Newtonsoft.Json.JsonConstructor]
    public Nation(string UniqueIdentifier, string? playerId, string nameLong,
        string nameShort, string colorPrimary, string colorTertiary,
        string noun, SerializedList<ProvinceEntity> provincesControlled,
        SerializedList<ProvinceEntity> provincesOwned, SerializedField<ProvinceEntity> captialProvince,
        SerializedField<NationalEconomy> economy) : base(UniqueIdentifier)
    {
        this.playerId = playerId;
        this.nameLong = nameLong;
        this.nameShort = nameShort;
        this.colorPrimary = colorPrimary;
        this.colorTertiary = colorTertiary;
        this.noun = noun;
    
        this.provincesControlled = provincesControlled;
        this.provincesOwned = provincesOwned;
        this.capitalProvince = captialProvince;
        
        this.economy = economy;
        score = new();

        Console.WriteLine("TODO: Implement serializing nation history.");

        this.history = new SerializedField<NationHistory>(new NationHistory(0));
    }

    [System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
    public Nation(string? playerId, Decoration decoration, IReadOnlyList<ProvinceEntity> provinces, ProvinceEntity captialProvince, NationHistory history) : base(Guid.NewGuid().ToString())
    {
        this.playerId = playerId;
        this.nameLong = decoration.nameLong;
        this.nameShort = decoration.nameShort;
        this.colorPrimary = decoration.colorPrimary;
        this.colorTertiary = decoration.colorTertiary;
        this.noun = decoration.noun;
    
        this.provincesControlled = new SerializedList<ProvinceEntity>(provinces);
        this.provincesOwned = new SerializedList<ProvinceEntity>(provinces);
        this.capitalProvince = new SerializedField<ProvinceEntity>(captialProvince);
        
        this.economy = new SerializedField<NationalEconomy>(new NationalEconomy());
        this.history = new SerializedField<NationHistory>(history);

        score = new();
    }

    public override string GetReadableName()
    {
        return $"Nation '{nameLong}', Capitol: '{capitalProvince.Get().definition.Get().GetReadableName()}";
    }


    internal override void Deserialize()
    {
        provincesControlled.Load();
        capitalProvince.Load();
    }

    public class Decoration
    {
        public required string nameLong;
        public required string nameShort;
        public required string colorPrimary;
        public required string colorTertiary;
        public required string noun;

        public override string ToString()
    {
        return $"[Nation Decoration] Long: '{nameLong}', Shortened: '{nameShort}', Verb: '{noun}', Colors ({colorPrimary}/{colorTertiary})";
    }
    }
}