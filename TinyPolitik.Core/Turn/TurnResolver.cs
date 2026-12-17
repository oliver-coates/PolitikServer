using Microsoft.Extensions.Logging;
using PolitikServer.TurnResolution.Economy;

namespace PolitikServer.TurnResolution;

public class TurnResolver
{
    private readonly ILogger<TurnResolver> _logger;
    
    private readonly ProvinceTurnResolver _provinceResolver;
    private readonly EconomyResolver _economyResolver;
    private readonly NationHistoryResolver _historyResolver;
    private readonly PowerStatusResolver _powerStatusResolver;
    private readonly NationScoreResolver _nationScoreResolver;


    public TurnResolver(ILogger<TurnResolver> logger, ProvinceTurnResolver provinceTurnResolver, EconomyResolver economyResolver, NationHistoryResolver historyResolver,
            PowerStatusResolver powerStatusResolver, NationScoreResolver nationScoreResolver)
    {
        _logger = logger;
        _provinceResolver = provinceTurnResolver;
        _economyResolver = economyResolver;
        _historyResolver = historyResolver;
        _powerStatusResolver = powerStatusResolver;
        _nationScoreResolver = nationScoreResolver;
    }

    public void NextTurn()
    {
        _logger.LogInformation("Starting turn resolution...");

        _provinceResolver.TickOccupation();
        _provinceResolver.TickPopulation();
        _provinceResolver.TickProvinceLevel();

        _economyResolver.Tick();

        _nationScoreResolver.Tick();
        _powerStatusResolver.Tick();

        _historyResolver.Tick();

        _logger.LogInformation("...Turn resolution finished.");
    }
}