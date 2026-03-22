using NUnit.Framework;
using UnoGame.Core.Models;
using UnoGame.Core.Engine;
using UnoGame.Core.Factory;
using UnoGame.Core.AI;
using NUnit.Framework.Legacy;

namespace UnoGame.Tests.Integration
{
    [TestFixture]
    public class GameFlowIntegrationTests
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
        public void CompleteGame_TwoPlayers_PlayToCompletion()
        {
            // Arrange
            var players = new List<Player>
            {
                new("p1", "Player 1"),
                new("p2", "Player 2")
            };
            var gameState = _engine.InitializeGame(players, GameVariant.Classic);

            // Act - Play until one player wins
            int turns = 0;
            while (gameState.Phase == GamePhase.Playing && turns < 1000)
            {
                var currentPlayer = gameState.CurrentPlayer;
                var validMoves = GetValidMovesForPlayer(currentPlayer, gameState);

                if (validMoves.Any())
                {
                    var card = validMoves.First();
                    _engine.PlayCard(currentPlayer.Id, card);
                }
                else
                {
                    _engine.DrawCard(currentPlayer.Id);
                }

                turns++;
            }

            // ClassicAssert
            ClassicAssert.AreEqual(GamePhase.Finished, gameState.Phase);
            var winner = gameState.Players.FirstOrDefault(p => p.Status == PlayerStatus.WonRound);
            ClassicAssert.IsNotNull(winner);
            ClassicAssert.LessOrEqual(winner.Hand.Count, 1); // Should have 0 or fewer cards
        }

        [Test]
        public void GameWithAI_CompletesSuccessfully()
        {
            // Arrange
            var players = new List<Player>
            {
                new("p1", "Human", false),
                new("ai1", "AI Easy", true)
            };
            var gameState = _engine.InitializeGame(players, GameVariant.Classic);

            // Act - Run game with AI taking turns
            int maxTurns = 500;
            while (gameState.Phase == GamePhase.Playing && maxTurns-- > 0)
            {
                var currentPlayer = gameState.CurrentPlayer;

                if (currentPlayer.IsAI)
                {
                    var aiEngine = new AIPlayerEngine(new GameRuleValidator());
                    var move = aiEngine.GetNextMove(gameState, currentPlayer, AIDifficulty.Easy);

                    if (move.Action == AIAction.Draw)
                    {
                        _engine.DrawCard(currentPlayer.Id);
                    }
                    else if (move.Card != null)
                    {
                        _engine.PlayCard(currentPlayer.Id, move.Card);
                    }
                }
                else
                {
                    // Skip human turn for integration test
                    var validMoves = GetValidMovesForPlayer(currentPlayer, gameState);
                    if (validMoves.Any())
                    {
                        _engine.PlayCard(currentPlayer.Id, validMoves.First());
                    }
                    else
                    {
                        _engine.DrawCard(currentPlayer.Id);
                    }
                }
            }

            // ClassicAssert
            ClassicAssert.AreEqual(GamePhase.Finished, gameState.Phase);
        }

        [Test]
        public void GameVariants_AllPlaySuccessfully()
        {
            // Arrange
            var variants = new[] { GameVariant.Classic, GameVariant.Flip, GameVariant.NoMercy };
            var players = new List<Player>
            {
                new("p1", "Player 1"),
                new("p2", "Player 2")
            };

            // Act & ClassicAssert
            foreach (var variant in variants)
            {
                var gameState = _engine.InitializeGame(players, variant);
                ClassicAssert.AreEqual(GamePhase.Playing, gameState.Phase);
                ClassicAssert.AreEqual(variant, gameState.Variant);
            }
        }

        private List<Card> GetValidMovesForPlayer(Player player, GameState gameState)
        {
            var validator = new GameRuleValidator();
            return validator.GetValidMoves(player.Hand, gameState.CurrentCard, gameState.Variant);
        }
    }
}
