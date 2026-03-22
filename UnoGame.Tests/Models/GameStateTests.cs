using NUnit.Framework;
using UnoGame.Core.Models;
using System.Collections.Generic;
using NUnit.Framework.Legacy;

namespace UnoGame.Tests.Models
{
    [TestFixture]
    public class GameStateTests
    {
        [Test]
        public void GameState_HasCorrectInitialValues()
        {
            // Act
            var gameState = new GameState();

            // ClassicAssert
            ClassicAssert.IsNotEmpty(gameState.GameId);
            ClassicAssert.AreEqual(GamePhase.Lobby, gameState.Phase);
            ClassicAssert.AreEqual(PlayDirection.Clockwise, gameState.Direction);
            ClassicAssert.AreEqual(0, gameState.Players.Count);
            ClassicAssert.AreEqual(0, gameState.DiscardPile.Count);
            ClassicAssert.AreEqual(0, gameState.CurrentPlayerIndex);
        }

        [Test]
        public void GetPlayer_FindsPlayer()
        {
            // Arrange
            var gameState = new GameState();
            var player = new Player("p1", "Test Player");
            gameState.Players.Add(player);

            // Act
            var foundPlayer = gameState.GetPlayer("p1");

            // ClassicAssert
            ClassicAssert.IsNotNull(foundPlayer);
            ClassicAssert.AreEqual("Test Player", foundPlayer.Name);
        }

        [Test]
        public void GetPlayerIndex_ReturnsCorrectIndex()
        {
            // Arrange
            var gameState = new GameState();
            gameState.Players.AddRange(new[]
            {
                new Player("p1", "Player 1"),
                new Player("p2", "Player 2"),
                new Player("p3", "Player 3")
            });

            // Act
            var index = gameState.GetPlayerIndex("p2");

            // ClassicAssert
            ClassicAssert.AreEqual(1, index);
        }

        [Test]
        public void CurrentCard_ReturnsLastDiscardCard()
        {
            // Arrange
            var gameState = new GameState();
            var card1 = new Card(CardColor.Red, CardType.Number, 5);
            var card2 = new Card(CardColor.Blue, CardType.Number, 3);
            gameState.DiscardPile.Add(card1);
            gameState.DiscardPile.Add(card2);

            // Act
            var currentCard = gameState.CurrentCard;

            // ClassicAssert
            ClassicAssert.AreEqual(card2, currentCard);
        }

        [Test]
        public void CurrentPlayer_ReturnsPlayerAtCurrentIndex()
        {
            // Arrange
            var gameState = new GameState();
            var player1 = new Player("p1", "Player 1");
            var player2 = new Player("p2", "Player 2");
            gameState.Players.Add(player1);
            gameState.Players.Add(player2);
            gameState.CurrentPlayerIndex = 1;

            // Act
            var currentPlayer = gameState.CurrentPlayer;

            // ClassicAssert
            ClassicAssert.AreEqual(player2, currentPlayer);
        }
    }
}
