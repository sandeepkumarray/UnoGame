using NUnit.Framework;
using UnoGame.Core.Models;
using NUnit.Framework.Legacy;

namespace UnoGame.Tests.Models
{
    [TestFixture]
    public class DeckTests
    {
        [Test]
        public void Deck_DrawCard_RemovesFromDeck()
        {
            // Arrange
            var cards = new List<Card>
            {
                new(CardColor.Red, CardType.Number, 5),
                new(CardColor.Blue, CardType.Number, 3)
            };
            var deck = new Deck(cards);

            // Act
            var drawn = deck.Draw();

            // ClassicAssert
            ClassicAssert.AreEqual(1, deck.Count);
        }

        [Test]
        public void Deck_DrawFromEmpty_ThrowsException()
        {
            // Arrange
            var deck = new Deck(new List<Card>());

            // Act & ClassicAssert
            ClassicAssert.Throws<InvalidOperationException>(() => deck.Draw());
        }

        [Test]
        public void Deck_DrawMultiple_ReturnsMultipleCards()
        {
            // Arrange
            var cards = Enumerable.Range(0, 20)
                .Select(i => new Card(CardColor.Red, CardType.Number, (i % 10)))
                .ToList();
            var deck = new Deck(cards);

            // Act
            var drawn = deck.DrawMultiple(5);

            // ClassicAssert
            ClassicAssert.AreEqual(5, drawn.Count);
            ClassicAssert.AreEqual(15, deck.Count);
        }

        [Test]
        public void Deck_AddCards_IncreasesCount()
        {
            // Arrange
            var deck = new Deck(new List<Card>());
            var cardsToAdd = new List<Card>
            {
                new(CardColor.Red, CardType.Number, 5),
                new(CardColor.Blue, CardType.Skip)
            };

            // Act
            deck.AddCards(cardsToAdd);

            // ClassicAssert
            ClassicAssert.AreEqual(2, deck.Count);
        }

        [Test]
        public void Deck_Shuffle_ChangesOrder()
        {
            // Arrange
            var cards = Enumerable.Range(0, 20)
                .Select((i) => new Card(CardColor.Red, CardType.Number, (i % 10)))
                .ToList();
            var originalOrder = string.Join(",", cards.Select(c => c.Id));
            var deck = new Deck(cards);

            // Act
            var newOrder = string.Join(",", deck.Cards.Select(c => c.Id));

            // ClassicAssert - Should almost certainly be different
            ClassicAssert.AreNotEqual(originalOrder, newOrder);
        }

        [Test]
        public void Deck_Clear_RemovesAllCards()
        {
            // Arrange
            var cards = new List<Card>
            {
                new(CardColor.Red, CardType.Number, 5),
                new(CardColor.Blue, CardType.Number, 3),
                new(CardColor.Green, CardType.Skip)
            };
            var deck = new Deck(cards);

            // Act
            deck.Clear();

            // ClassicAssert
            ClassicAssert.AreEqual(0, deck.Count);
        }
    }
}
