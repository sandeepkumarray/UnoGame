
using UnoGame.Core.AI;
using UnoGame.Core.Models;

namespace UnoGame.Core.AI
{
    /// <summary>
    /// AI player logic with difficulty levels
    /// </summary>
    public interface IAIPlayer
    {
        AIMove GetNextMove(GameState gameState, Player aiPlayer, AIDifficulty difficulty);
    }
}