namespace UnoGame.Core.Models
{
    /// <summary>
    /// Manages card deck operations
    /// </summary>
    public class Deck
    {
        private readonly List<Card> _cards = new();
        private readonly Random _random = new();

        public IReadOnlyList<Card> Cards => _cards.AsReadOnly();
        public int Count => _cards.Count;

        public Deck(List<Card> initialCards = null)
        {
            if (initialCards != null)
            {
                _cards.AddRange(initialCards);
            }
        }

        /// <summary>Draw the top card from the deck</summary>
        public Card Draw()
        {
            if (_cards.Count == 0)
                throw new InvalidOperationException("Cannot draw from empty deck");

            var card = _cards[0];
            _cards.RemoveAt(0);
            return card;
        }

        /// <summary>Draw multiple cards</summary>
        public List<Card> DrawMultiple(int count)
        {
            var drawn = new List<Card>();
            for (int i = 0; i < count; i++)
            {
                drawn.Add(Draw());
            }
            return drawn;
        }

        /// <summary>Add cards back to the deck</summary>
        public void AddCards(List<Card> cards)
        {
            _cards.AddRange(cards);
        }

        /// <summary>Add a single card</summary>
        public void AddCard(Card card)
        {
            _cards.Add(card);
        }

        /// <summary>Shuffle the deck</summary>
        public void Shuffle()
        {
            for (int i = _cards.Count - 1; i > 0; i--)
            {
                int randomIndex = _random.Next(i + 1);
                (_cards[i], _cards[randomIndex]) = (_cards[randomIndex], _cards[i]);
            }
        }

        /// <summary>Clear all cards from deck</summary>
        public void Clear()
        {
            _cards.Clear();
        }
    }
}
