using NUnit.Framework;
using UnoGame.Core.Models;
using NUnit.Framework.Legacy;

namespace UnoGame.Tests.Models
{
    [TestFixture]
    public class PlayerTests
    {
        [Test]
        public void Player_CanAddCard()
        {
            // Arrange
            var player = new Player("p1", "Test Player");
            var card = new Card(CardColor.Red, CardType.Number, 5);

            // Act
            player.AddCard(card);

            // ClassicAssert
            ClassicAssert.AreEqual(1, player.Hand.Count);
            ClassicAssert.Contains(card, player.Hand);
        }

        [Test]
        public void Player_CanAddMultipleCards()
        {
            // Arrange
            var player = new Player("p1", "Test Player");
            var cards = new List<Card>
            {
                new(CardColor.Red, CardType.Number, 5),
                new(CardColor.Blue, CardType.Skip),
                new(CardColor.Yellow, CardType.DrawTwo)
            };

            // Act
            player.AddCards(cards);

            // ClassicAssert
            ClassicAssert.AreEqual(3, player.Hand.Count);
        }

        [Test]
        public void Player_CanRemoveCard()
        {
            // Arrange
            var player = new Player("p1", "Test Player");
            var card = new Card(CardColor.Red, CardType.Number, 5);
            player.AddCard(card);

            // Act
            var removed = player.RemoveCard(card);

            // ClassicAssert
            ClassicAssert.IsTrue(removed);
            ClassicAssert.AreEqual(0, player.Hand.Count);
        }

        [Test]
        public void Player_GetHandScore_CalculatesCorrectly()
        {
            // Arrange
            var player = new Player("p1", "Test Player");
            player.AddCards(new List<Card>
            {
                new(CardColor.Red, CardType.Number, 5),      // 5 points
                new(CardColor.Blue, CardType.Number, 3),     // 3 points
                new(CardColor.Green, CardType.Skip),         // 20 points
                new(CardColor.Yellow, CardType.DrawTwo),     // 20 points
                new(CardColor.Wild, CardType.DrawFour)       // 50 points
            });

            // Act
            var score = player.GetHandScore();

            // ClassicAssert
            ClassicAssert.AreEqual(5 + 3 + 20 + 20 + 50, score);
        }

        [Test]
        public void Player_IsAI_Property()
        {
            // Arrange
            var humanPlayer = new Player("p1", "Human", false);
            var aiPlayer = new Player("ai1", "AI", true);

            // ClassicAssert
            ClassicAssert.IsFalse(humanPlayer.IsAI);
            ClassicAssert.IsTrue(aiPlayer.IsAI);
        }
    }
}
