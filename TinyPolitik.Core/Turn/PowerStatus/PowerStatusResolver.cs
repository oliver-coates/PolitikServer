using Microsoft.Extensions.Logging;
using PolitikServer.Core;

namespace PolitikServer.TurnResolution;

public class PowerStatusResolver
{
    
    private readonly ILogger<NationHistoryResolver> _logger;
    private readonly EntityLibrary _entities;

    public PowerStatusResolver(EntityLibrary entities, ILogger<NationHistoryResolver> logger)
    {
        _logger = logger;
        _entities = entities;
    }

    public void Tick()
    {
        foreach (Nation nation in _entities.GetAll<Nation>())
        {
            _logger.LogInformation($"Observing nation {nation.nameLong}, which has a score of {nation.score.totalScore}");
        }
    }
}