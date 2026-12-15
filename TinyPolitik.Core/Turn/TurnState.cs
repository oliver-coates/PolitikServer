namespace PolitikServer.Core;

/// <summary>
/// Tracks the turnstate.
/// </summary>
public class TurnState
{
    public int CurrentTurn { get; private set; } = 0;
    
    /// <summary>
    /// Increments the turn
    /// </summary>
    public void Advance()
    {
        CurrentTurn++;
    }

    /// <summary>
    /// Sets the turn, used for restoring from a saved game.
    /// </summary>
    public void Restore(int turn)
    {
        CurrentTurn = turn;
    }
}