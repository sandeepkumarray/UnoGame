using UnoGame.Core.Models;

namespace UnoGame.Core.Factory
{
    public class CardFactory : ICardFactory
    {
        /// <summary>Create a deck for the specified game variant</summary>
        public Deck CreateDeck(GameVariant variant)
        {
            return variant switch
            {
                GameVariant.Classic => CreateClassicDeck(),
                GameVariant.Flip => CreateFlipDeck(),
                GameVariant.NoMercy => CreateNoMercyDeck(),
                _ => throw new ArgumentException($"Unknown variant: {variant}")
            };
        }

        /// <summary>Create a standard UNO deck (108 cards)</summary>
        private Deck CreateClassicDeck()
        {
            var cards = new List<Card>();
            var colors = new[] { CardColor.Red, CardColor.Yellow, CardColor.Green, CardColor.Blue };

            // Number cards: 0-9 (0 once per color, 1-9 twice per color)
            foreach (var color in colors)
            {
                cards.Add(new Card(color, CardType.Number, 0));
                for (int i = 1; i <= 9; i++)
                {
                    cards.Add(new Card(color, CardType.Number, i));
                    cards.Add(new Card(color, CardType.Number, i));
                }

                // Action cards (2 each per color)
                for (int i = 0; i < 2; i++)
                {
                    cards.Add(new Card(color, CardType.Skip));
                    cards.Add(new Card(color, CardType.Reverse));
                    cards.Add(new Card(color, CardType.DrawTwo));
                }
            }

            // Wild cards (4 each)
            for (int i = 0; i < 4; i++)
            {
                cards.Add(new Card(CardColor.Wild, CardType.Wild));
                cards.Add(new Card(CardColor.Wild, CardType.DrawFour));
            }

            var deck = new Deck(cards);
            deck.Shuffle();
            return deck;
        }

        /// <summary>Create UNO Flip deck (includes flip cards)</summary>
        private Deck CreateFlipDeck()
        {
            // For now, use classic deck as base
            // In full implementation, would have double-sided cards
            return CreateClassicDeck();
        }

        /// <summary>Create UNO No Mercy deck (includes aggressive cards)</summary>
        private Deck CreateNoMercyDeck()
        {
            var cards = new List<Card>(CreateClassicDeck().Cards);

            var colors = new[] { CardColor.Red, CardColor.Yellow, CardColor.Green, CardColor.Blue };

            // Add No Mercy specific cards
            foreach (var color in colors)
            {
                cards.Add(new Card(color, CardType.SkipEveryone));
                cards.Add(new Card(color, CardType.Discard));
            }

            // Add wild variants
            for (int i = 0; i < 2; i++)
            {
                cards.Add(new Card(CardColor.Wild, CardType.WildDraw10));
                cards.Add(new Card(CardColor.Wild, CardType.WildDraw6));
                cards.Add(new Card(CardColor.Wild, CardType.WildReverseDrawFour));
            }

            var deck = new Deck(cards);
            deck.Shuffle();
            return deck;
        }
    }
}
