using UnoGame.Core.Models;

namespace UnoGame.Core.Factory
{
    /// <summary>
    /// Factory for creating card decks based on game variant
    /// </summary>
    public interface ICardFactory
    {
        Deck CreateDeck(GameVariant variant);
    }
}