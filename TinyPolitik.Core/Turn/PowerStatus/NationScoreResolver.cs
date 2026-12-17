using PolitikServer.Core;

namespace PolitikServer.TurnResolution;

public class NationScoreResolver
{
    private readonly EntityLibrary _entities;

    public NationScoreResolver(EntityLibrary entities)
    {
        _entities = entities;
    }

    public void Tick()
    {
        foreach (Nation nation in _entities.GetAll<Nation>())
        {
            NationScore score = nation.score;

            score.industrialCapacity = CalculateIndustrialScore(nation);

            score.totalScore = CalculateTotalScore(nation);
        }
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

    private int CalculateTotalScore(Nation nation)
    {
        // For now, we will just calculate score as:
        
        int totalScore = 0;

        // 10 pts per industrial capacity
        totalScore += 10 * nation.score.industrialCapacity;
        
        // 1 pt per 10,000 pop
        totalScore += (int) (0.0001f * nation.economy.Get().totalPopulation);
        
        // 25 pt per province controlled
        totalScore += 25 * nation.provincesControlled.Get().Count;

        return totalScore;
    }
}