using NUnit.Framework;
using UnoGame.Core.Models;
using UnoGame.Core.Factory;
using System.Linq;
using NUnit.Framework.Legacy;

namespace UnoGame.Tests.Factory
{
    [TestFixture]
    public class CardFactoryTests
    {
        private ICardFactory _factory;

        [SetUp]
        public void Setup()
        {
            _factory = new CardFactory();
        }

        [Test]
        public void CreateClassicDeck_ReturnsCorrectNumberOfCards()
        {
            // Act
            var deck = _factory.CreateDeck(GameVariant.Classic);

            // ClassicAssert - Classic UNO has 108 cards
            ClassicAssert.AreEqual(108, deck.Count);
        }

        [Test]
        public void CreateClassicDeck_HasAllColors()
        {
            // Act
            var deck = _factory.CreateDeck(GameVariant.Classic);

            // ClassicAssert
            var colors = deck.Cards.Select(c => c.Color).Distinct();
            ClassicAssert.That(colors, Does.Contain(CardColor.Red));
            ClassicAssert.That(colors, Does.Contain(CardColor.Yellow));
            ClassicAssert.That(colors, Does.Contain(CardColor.Green));
            ClassicAssert.That(colors, Does.Contain(CardColor.Blue));
            ClassicAssert.That(colors, Does.Contain(CardColor.Wild));
        }

        [Test]
        public void CreateClassicDeck_HasNumberCards()
        {
            // Act
            var deck = _factory.CreateDeck(GameVariant.Classic);
            var numberCards = deck.Cards.Where(c => c.Type == CardType.Number);

            // ClassicAssert
            ClassicAssert.Greater(numberCards.Count(), 0);
            ClassicAssert.That(numberCards.Select(c => c.Number), Has.All.GreaterThanOrEqualTo(0));
            ClassicAssert.That(numberCards.Select(c => c.Number), Has.All.LessThanOrEqualTo(9));
        }

        [Test]
        public void CreateClassicDeck_HasActionCards()
        {
            // Act
            var deck = _factory.CreateDeck(GameVariant.Classic);
            var actionCards = deck.Cards.Where(c => 
                c.Type == CardType.Skip || 
                c.Type == CardType.Reverse || 
                c.Type == CardType.DrawTwo);

            // ClassicAssert
            ClassicAssert.Greater(actionCards.Count(), 0);
        }

        [Test]
        public void CreateClassicDeck_HasWildCards()
        {
            // Act
            var deck = _factory.CreateDeck(GameVariant.Classic);
            var wildCards = deck.Cards.Where(c => c.IsWild);

            // ClassicAssert
            ClassicAssert.AreEqual(8, wildCards.Count()); // 4 Wild + 4 DrawFour
        }

        [Test]
        public void CreateClassicDeck_Shuffled()
        {
            // Act
            var deck1 = _factory.CreateDeck(GameVariant.Classic);
            var deck2 = _factory.CreateDeck(GameVariant.Classic);

            // ClassicAssert - Should be different order (extremely unlikely to be same)
            var order1 = string.Join(",", deck1.Cards.Select(c => c.Id));
            var order2 = string.Join(",", deck2.Cards.Select(c => c.Id));
            ClassicAssert.AreNotEqual(order1, order2);
        }

        [Test]
        public void CreateNoMercyDeck_HasMoreCardsThanClassic()
        {
            // Act
            var classicDeck = _factory.CreateDeck(GameVariant.Classic);
            var noMercyDeck = _factory.CreateDeck(GameVariant.NoMercy);

            // ClassicAssert
            ClassicAssert.Greater(noMercyDeck.Count, classicDeck.Count);
        }
    }
}
