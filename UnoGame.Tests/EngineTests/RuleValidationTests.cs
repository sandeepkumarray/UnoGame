using NUnit.Framework;
using UnoGame.Core.Models;
using UnoGame.Core.Engine;
using NUnit.Framework.Legacy;

namespace UnoGame.Tests.Engine
{
    [TestFixture]
    public class RuleValidationTests
    {
        private IGameRuleValidator _validator;

        [SetUp]
        public void Setup()
        {
            _validator = new GameRuleValidator();
        }

        [Test]
        public void ValidatePlay_WildCard_AlwaysValid()
        {
            // Arrange
            var wildCard = new Card(CardColor.Wild, CardType.Wild);
            var topCard = new Card(CardColor.Red, CardType.Number, 5);

            // Act
            var result = _validator.ValidatePlay(wildCard, topCard, GameVariant.Classic);

            // ClassicAssert
            ClassicAssert.IsTrue(result.IsValid);
        }

        [Test]
        public void ValidatePlay_MatchingColor_Valid()
        {
            // Arrange
            var card = new Card(CardColor.Red, CardType.Number, 7);
            var topCard = new Card(CardColor.Red, CardType.Number, 5);

            // Act
            var result = _validator.ValidatePlay(card, topCard, GameVariant.Classic);

            // ClassicAssert
            ClassicAssert.IsTrue(result.IsValid);
        }

        [Test]
        public void ValidatePlay_MatchingNumber_Valid()
        {
            // Arrange
            var card = new Card(CardColor.Yellow, CardType.Number, 5);
            var topCard = new Card(CardColor.Red, CardType.Number, 5);

            // Act
            var result = _validator.ValidatePlay(card, topCard, GameVariant.Classic);

            // ClassicAssert
            ClassicAssert.IsTrue(result.IsValid);
        }

        [Test]
        public void ValidatePlay_MatchingType_Valid()
        {
            // Arrange
            var card = new Card(CardColor.Red, CardType.Skip);
            var topCard = new Card(CardColor.Blue, CardType.Skip);

            // Act
            var result = _validator.ValidatePlay(card, topCard, GameVariant.Classic);

            // ClassicAssert
            ClassicAssert.IsTrue(result.IsValid);
        }

        [Test]
        public void ValidatePlay_NoMatch_Invalid()
        {
            // Arrange
            var card = new Card(CardColor.Red, CardType.Number, 7);
            var topCard = new Card(CardColor.Blue, CardType.Number, 5);

            // Act
            var result = _validator.ValidatePlay(card, topCard, GameVariant.Classic);

            // ClassicAssert
            ClassicAssert.IsFalse(result.IsValid);
            ClassicAssert.IsNotEmpty(result.ErrorMessage);
        }

        [Test]
        public void GetValidMoves_ReturnsOnlyValidCards()
        {
            // Arrange
            var hand = new List<Card>
            {
                new(CardColor.Red, CardType.Number, 5),
                new(CardColor.Red, CardType.Number, 7),
                new(CardColor.Yellow, CardType.Number, 3),
                new(CardColor.Wild, CardType.Wild)
            };
            var topCard = new Card(CardColor.Red, CardType.Number, 2);

            // Act
            var validMoves = _validator.GetValidMoves(hand, topCard, GameVariant.Classic);

            // ClassicAssert
            ClassicAssert.AreEqual(3, validMoves.Count); // Both reds and wild
            ClassicAssert.IsFalse(validMoves.Contains(hand[2])); // Yellow 3 is not valid
        }

        [Test]
        public void CanPlayCard_ReturnsBool()
        {
            // Arrange
            var validCard = new Card(CardColor.Red, CardType.Number, 5);
            var invalidCard = new Card(CardColor.Yellow, CardType.Number, 3);
            var topCard = new Card(CardColor.Red, CardType.Number, 2);

            // Act
            var canPlayValid = _validator.CanPlayCard(validCard, topCard, GameVariant.Classic);
            var canPlayInvalid = _validator.CanPlayCard(invalidCard, topCard, GameVariant.Classic);

            // ClassicAssert
            ClassicAssert.IsTrue(canPlayValid);
            ClassicAssert.IsFalse(canPlayInvalid);
        }
    }
}
