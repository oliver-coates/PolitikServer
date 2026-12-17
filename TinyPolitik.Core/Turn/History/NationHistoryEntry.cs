namespace PolitikServer.TurnResolution;

public class NationHistoryEntry
{
    public required int turnNum;
    public int totalScore { get; internal set; }

    // --- MILITARY:

    // --- INDUSTRY:
    
    /// <summary>
    /// Score calcualted as 1 point per level of factory within a nation.
    /// E.g. 3 level 1 factories = 3 points, or 1 level 3 factories = 3 points.
    /// </summary>
    public required int industrialCapacity; 

    /// <summary>
    /// Total power consumption.
    /// </summary>
    public required int powerConsumption;

    /// <summary>
    /// Total power production.
    /// </summary>
    public required int powerProduction;


    // --- SIZE:
    
    public required int numProvinces;

    /// <summary>
    /// Total population.
    /// </summary>
    public required long totalPopulation;
    
    /// <summary>
    /// Total pop / num provinces
    /// </summary>
    public required int averagePopulation;
}