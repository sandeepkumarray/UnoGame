using UnoGame.Core.Models;

namespace UnoGame.Core.Engine
{
    /// <summary>
    /// Validates card plays according to UNO variant rules
    /// </summary>
    public interface IGameRuleValidator
    {
        ValidationResult ValidatePlay(Card card, Card topCard, GameVariant variant);
        bool CanPlayCard(Card card, Card topCard, GameVariant variant);
        List<Card> GetValidMoves(List<Card> hand, Card topCard, GameVariant variant);
    }
}