using NUnit.Framework;
using UnoGame.Core.Models;
using UnoGame.Core.Engine;
using UnoGame.Core.Factory;
using UnoGame.Core.AI;
using System.Diagnostics;
using NUnit.Framework.Legacy;

namespace UnoGame.Tests.Performance
{
    [TestFixture]
    public class PerformanceTests
    {
        private UnoGameEngine _engine;

        [SetUp]
        public void Setup()
        {
            var cardFactory = new CardFactory();
            var ruleValidator = new GameRuleValidator();
            var aiEngine = new AIPlayerEngine(ruleValidator);
            _engine = new UnoGameEngine(cardFactory, ruleValidator, aiEngine);
        }

        [Test]
        public void GameInitialization_CompletesQuickly()
        {
            // Arrange
            var players = new List<Player>
            {
                new("p1", "Player 1"),
                new("p2", "Player 2"),
                new("p3", "Player 3"),
                new("p4", "Player 4")
            };
            var stopwatch = Stopwatch.StartNew();

            // Act
            _engine.InitializeGame(players, GameVariant.Classic);
            stopwatch.Stop();

            // ClassicAssert - Should complete in under 100ms
            ClassicAssert.Less(stopwatch.ElapsedMilliseconds, 100,
                $"Game initialization took {stopwatch.ElapsedMilliseconds}ms");
        }

        [Test]
        public void CardPlay_HasLowLatency()
        {
            // Arrange
            var players = new List<Player>
            {
                new("p1", "Player 1"),
                new("p2", "Player 2")
            };
            var gameState = _engine.InitializeGame(players, GameVariant.Classic);
            var card = gameState.Players[0].Hand[0];
            var stopwatch = Stopwatch.StartNew();

            // Act
            _engine.PlayCard(gameState.Players[0].Id, card);
            stopwatch.Stop();

            // ClassicAssert - Should complete in under 10ms
            ClassicAssert.Less(stopwatch.ElapsedMilliseconds, 10,
                $"Card play took {stopwatch.ElapsedMilliseconds}ms");
        }

        [Test]
        public void DeckReshuffling_PerformanceIsAcceptable()
        {
            // Arrange
            var players = new List<Player>
            {
                new("p1", "Player 1"),
                new("p2", "Player 2")
            };
            var gameState = _engine.InitializeGame(players, GameVariant.Classic);

            // Empty draw pile
            while (gameState.DrawPile.Count > 0)
                gameState.DrawPile.Draw();

            var stopwatch = Stopwatch.StartNew();

            // Act
            _engine.DrawCard(gameState.Players[0].Id);
            stopwatch.Stop();

            // ClassicAssert - Reshuffling should be fast
            ClassicAssert.Less(stopwatch.ElapsedMilliseconds, 50,
                $"Reshuffling took {stopwatch.ElapsedMilliseconds}ms");
        }

        [Test]
        public void RuleValidation_HandlesLargeHands()
        {
            // Arrange
            var validator = new GameRuleValidator();
            var hand = new List<Card>();
            for (int i = 0; i < 100; i++)
            {
                hand.Add(new Card(CardColor.Red, CardType.Number, i % 10));
            }
            var topCard = new Card(CardColor.Blue, CardType.Number, 5);
            var stopwatch = Stopwatch.StartNew();

            // Act
            var validMoves = validator.GetValidMoves(hand, topCard, GameVariant.Classic);
            stopwatch.Stop();

            // ClassicAssert
            ClassicAssert.Less(stopwatch.ElapsedMilliseconds, 50,
                $"Validation took {stopwatch.ElapsedMilliseconds}ms for 100 cards");
        }
    }
}
