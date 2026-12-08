using PolitikServer.Core;
using System.Linq;

namespace PolitikServer.TurnResolution.Economy;

public class ResourceTally
{
    private Dictionary<StrategicResource, int> _results;
    public IReadOnlyDictionary<StrategicResource, int> results => _results;
    private readonly DefinitionLibrary _definitions;

    public ResourceTally(DefinitionLibrary definitions)
    {
        _definitions = definitions;

        _results = new();

        Flush();
    }

    /// <summary>
    /// Clears the tally
    /// </summary>
    public void Flush()
    {
        _results = _definitions.GetAll<StrategicResource>().ToDictionary(resource => resource, _ => 0);     
    }

    /// <summary>
    /// Calculates the resources extracted by a nation.
    /// Will append the results to the existing results dictionary. So call Flush() beforehand if you want to find for just this nation. 
    /// </summary>
    internal Dictionary<StrategicResource, int> CalculateNationExtraction(Nation nation)
    {
        foreach (ProvinceEntity provinceEntity in nation.provincesControlled.Get())
        {
            // Province development level provides additional resources:
            ProvinceDevelopmentLevel developmentLevel = provinceEntity.developmentLevel.Get();
            int resourcesFromPopulation = developmentLevel.ResourcesProvided;

            foreach (ProvinceFeature feature in provinceEntity.definition.Get().Features.Get())
            {
                foreach (StrategicResource resource in feature.StrategicResources)
                {
                    // We can add additional logic in here, some buildings might give resource bonus...
                    int amount = resourcesFromPopulation;

                    _results[resource] += amount;
                }
            }
            
        }

        return _results;
    }
}