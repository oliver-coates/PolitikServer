using Microsoft.Extensions.Logging;

namespace PolitikServer.Core;


/// <summary>
/// Helper class for constructing nations
/// </summary>
public class NationCreator
{
    private readonly ILogger<NationCreator> _logger;
    private readonly EntityLibrary _entityLibrary;
    private readonly TurnState _turnState;

    public NationCreator(ILogger<NationCreator> logger, EntityLibrary entityLibrary, TurnState turnState)
    {
        _logger = logger;
        _entityLibrary = entityLibrary;
        _turnState = turnState;
    }

    internal Nation GenerateNation(INationCreationType creation)
    {
        Nation.Decoration randDecoration = RandomCountryGenerator.Generate();
        ProvinceEntity capitol = RandomUtil.Pick(creation.Provinces);

        Nation newNation = new(
            null,
            randDecoration,
            creation.Provinces,
            capitol
        );

        // Register the new nation with all of its controlled provinces
        foreach (ProvinceEntity controlledProvince in creation.Provinces)
        {
            controlledProvince.occupierNation.Set(newNation);
            controlledProvince.ownerNation.Set(newNation);
        }

        _logger.LogInformation($"Initialised new nation: '{newNation.nameLong}'. Reason: '{creation.LoggerCreationDescription}'");

        // Setup the history for this new nation
        NationHistory history = new NationHistory(Guid.NewGuid().ToString(), newNation, _turnState.CurrentTurn);
        _entityLibrary.Add<NationHistory>(history);

        return newNation;
    }
}

/// <summary>
/// Interface describing the creation of a nation.
/// </summary>
public interface INationCreationType
{
    /// <summary>
    /// The provinces this nation starts in
    /// </summary>
    public ProvinceEntity[] Provinces { get; }

    /// <summary>
    /// A short string for the logger to describe the creation of the world.
    /// </summary>
    public string LoggerCreationDescription { get; }
}

public class NationCreateAtGameStart : INationCreationType
{
    private readonly ProvinceEntity[] _startingProvinces;
    public ProvinceEntity[] Provinces => _startingProvinces;

    public string LoggerCreationDescription => "Created at game start.";

    public NationCreateAtGameStart(ProvinceEntity[] startingProvinces)
    {
        _startingProvinces = startingProvinces;
    }
}

public class CreateFromSeperatism : INationCreationType
{
    public ProvinceEntity[] Provinces => throw new NotImplementedException();

    public string LoggerCreationDescription => "Created from seperatism";
}