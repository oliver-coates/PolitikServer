using Microsoft.Extensions.Logging;
using PolitikServer.Core;

namespace PolitikServer.TurnResolution;

public class NationHistoryResolver
{
    private ILogger<NationHistoryResolver> _logger;
    private readonly EntityLibrary _entities;
    private readonly DefinitionLibrary _definitions;
    private readonly TurnState _turnState;


    public NationHistoryResolver(ILogger<NationHistoryResolver> logger, EntityLibrary entityLibrary, DefinitionLibrary definitionLibrary, TurnState turnState)
    {
        _logger = logger;
        _entities = entityLibrary;
        _definitions = definitionLibrary;
        _turnState = turnState;
    }

    public void Tick()
    {
        foreach (Nation nation in _entities.GetAll<Nation>())
        {
            var history = nation.history.Get();

            var newEntry = RecordHistory(nation);

            history.AddHistoryEntry(newEntry);
        }
    }

    private NationHistoryEntry RecordHistory(Nation nation)
    {
        // Formula for determining score of the nation.

        NationalEconomy economy = nation.economy.Get();

        int numProvinces = nation.provincesOwned.Get().Count;
        int averagePopulation = (int) (economy.totalPopulation / numProvinces);

        NationHistoryEntry entry = new NationHistoryEntry()
        {
            turnNum = _turnState.CurrentTurn,

            powerConsumption = economy.powerConsumption,
            powerProduction = economy.powerGeneration,
            industrialCapacity = CalculateIndustrialScore(nation),

            numProvinces = numProvinces,
            totalPopulation = economy.totalPopulation,
            averagePopulation = averagePopulation,
        };

        entry.totalScore = CalculateTotalScore(entry);

        return entry;
    }

    private int CalculateIndustrialScore(Nation nation)
    {
        int totalScore = 0;

        foreach (ProvinceEntity province in nation.provincesControlled.Get())
        {
            foreach (BuildingEntity buildingEntity in province.buildings)
            {
                totalScore += buildingEntity.level;
            }
        }

        return totalScore;
    }

    private int CalculateTotalScore(NationHistoryEntry entry)
    {
        // For now, we will just calculate score as:
        
        int totalScore = 0;

        // 10 pts per industrial capacity
        totalScore += 10 * entry.industrialCapacity;
        
        // 1 pt per 10,000 pop
        totalScore += (int) (0.0001f * entry.totalPopulation);
        
        // 25 pt per province controlled
        totalScore += 25 * entry.numProvinces;

        return totalScore;
    }

}