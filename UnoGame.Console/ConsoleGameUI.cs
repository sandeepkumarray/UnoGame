using System;
using System.Collections.Generic;
using System.Linq;
using UnoGame.Core.Models;
using UnoGame.Core.Engine;
using UnoGame.Core.Factory;
using UnoGame.Core.AI;

namespace UnoGame.Console
{
    public class ConsoleGameUI
    {
        private UnoGameEngine _engine;
        private GameState _gameState;
        private readonly ICardFactory _cardFactory = new CardFactory();
        private readonly IGameRuleValidator _ruleValidator = new GameRuleValidator();
        private readonly IAIPlayer _aiEngine;
        private string _currentPlayerId;

        public ConsoleGameUI()
        {
            _aiEngine = new AIPlayerEngine(_ruleValidator);
            _engine = new UnoGameEngine(_cardFactory, _ruleValidator, _aiEngine);
            _engine.GameEventRaised += OnGameEvent;
        }

        private void OnGameEvent(object sender, GameEventArgs e)
        {
            System.Console.WriteLine($"\n[EVENT] {e.Message}\n");
        }

        public void Start()
        {
            System.Console.Clear();
            System.Console.WriteLine("╔════════════════════════════════════╗");
            System.Console.WriteLine("║     UNO GAME ENGINE - CONSOLE      ║");
            System.Console.WriteLine("║          TEST HARNESS              ║");
            System.Console.WriteLine("╚════════════════════════════════════╝\n");

            MainMenu();
        }

        private void MainMenu()
        {
            while (true)
            {
                System.Console.WriteLine("\n═══════════════════════════════════");
                System.Console.WriteLine("           MAIN MENU");
                System.Console.WriteLine("═══════════════════════════════════");
                System.Console.WriteLine("1. Start New Game (2 Players)");
                System.Console.WriteLine("2. Start New Game (4 Players)");
                System.Console.WriteLine("3. Start New Game (with AI)");
                System.Console.WriteLine("4. Select Game Variant");
                System.Console.WriteLine("5. Run Unit Tests");
                System.Console.WriteLine("6. Exit");
                System.Console.WriteLine("═══════════════════════════════════\n");

                System.Console.Write("Select option: ");
                var choice = System.Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        InitializeGame(2, GameVariant.Classic, false);
                        break;
                    case "2":
                        InitializeGame(4, GameVariant.Classic, false);
                        break;
                    case "3":
                        InitializeGame(2, GameVariant.Classic, true);
                        break;
                    case "4":
                        SelectVariant();
                        break;
                    case "5":
                        RunUnitTests();
                        break;
                    case "6":
                        System.Console.WriteLine("\nGoodbye!");
                        return;
                    default:
                        System.Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }

        private void SelectVariant()
        {
            System.Console.WriteLine("\n╔════════════════════════════════════╗");
            System.Console.WriteLine("║      SELECT GAME VARIANT           ║");
            System.Console.WriteLine("╚════════════════════════════════════╝");
            System.Console.WriteLine("1. Classic UNO");
            System.Console.WriteLine("2. UNO Flip");
            System.Console.WriteLine("3. UNO No Mercy");

            System.Console.Write("\nSelect variant: ");
            var choice = System.Console.ReadLine();

            var variant = choice switch
            {
                "1" => GameVariant.Classic,
                "2" => GameVariant.Flip,
                "3" => GameVariant.NoMercy,
                _ => GameVariant.Classic
            };

            System.Console.Write("Number of players (2-8): ");
            if (!int.TryParse(System.Console.ReadLine(), out int playerCount) || playerCount < 2 || playerCount > 8)
                playerCount = 2;

            InitializeGame(playerCount, variant, false);
        }

        private void InitializeGame(int playerCount, GameVariant variant, bool withAI)
        {
            var players = new List<Player>();

            for (int i = 0; i < playerCount; i++)
            {
                if (withAI && i > 0)
                {
                    players.Add(new Player($"ai_{i}", $"AI Player {i}", true));
                }
                else
                {
                    System.Console.Write($"Enter name for Player {i + 1}: ");
                    var name = System.Console.ReadLine() ?? $"Player {i + 1}";
                    players.Add(new Player($"p_{i}", name, false));
                }
            }

            _currentPlayerId = players[0].Id;
            _gameState = _engine.InitializeGame(players, variant);
            PlayGame();
        }

        private void PlayGame()
        {
            while (_gameState.Phase == GamePhase.Playing)
            {
                DisplayGameState();
                ProcessTurn();
            }

            DisplayGameOver();
        }

        private void DisplayGameState()
        {
            System.Console.Clear();
            System.Console.WriteLine("╔════════════════════════════════════╗");
            System.Console.WriteLine("║        UNO - GAME IN PROGRESS      ║");
            System.Console.WriteLine("╚════════════════════════════════════╝\n");

            // Display other players
            System.Console.WriteLine("┌─────────────────────────────────────┐");
            System.Console.WriteLine("│           OTHER PLAYERS             │");
            System.Console.WriteLine("└─────────────────────────────────────┘");
            foreach (var player in _gameState.Players.Where(p => p.Id != _currentPlayerId))
            {
                System.Console.WriteLine($"  {player.Name,-20} | Cards: {player.Hand.Count,2} | Score: {player.Score,3}");
            }

            // Display current card
            System.Console.WriteLine("\n┌─────────────────────────────────────┐");
            System.Console.WriteLine("│          CURRENT CARD               │");
            System.Console.WriteLine("└─────────────────────────────────────┘");
            var currentCard = _gameState.CurrentCard;
            if (currentCard != null)
            {
                System.Console.WriteLine($"  {currentCard.GetDisplayName(),30}");
            }

            // Display turn info
            var currentPlayer = _gameState.CurrentPlayer;
            System.Console.WriteLine($"\n  Current Turn: {currentPlayer.Name}");
            System.Console.WriteLine($"  Draw Pile: {_gameState.DrawPile.Count} cards");
            System.Console.WriteLine($"  Discard Pile: {_gameState.DiscardPile.Count} cards");

            // Display player hand
            System.Console.WriteLine("\n┌─────────────────────────────────────┐");
            System.Console.WriteLine("│          YOUR HAND                  │");
            System.Console.WriteLine("└─────────────────────────────────────┘");
            var currPlayer = _gameState.GetPlayer(_currentPlayerId);
            for (int i = 0; i < currPlayer.Hand.Count; i++)
            {
                System.Console.WriteLine($"  [{i}] {currPlayer.Hand[i].GetDisplayName()}");
            }
        }

        private void ProcessTurn()
        {
            var currentPlayer = _gameState.CurrentPlayer;

            if (currentPlayer.IsAI)
            {
                System.Console.WriteLine("\n[AI is thinking...]");
                System.Threading.Thread.Sleep(1500);

                var move = _aiEngine.GetNextMove(_gameState, currentPlayer, AIDifficulty.Medium);

                if (move.Action == AIAction.Draw)
                {
                    var drawResult = _engine.DrawCard(currentPlayer.Id);
                    System.Console.WriteLine($"{currentPlayer.Name} drew a card.");
                }
                else if (move.Card != null)
                {
                    var playResult = _engine.PlayCard(currentPlayer.Id, move.Card, move.SelectedColor);
                    if (playResult.IsSuccess)
                    {
                        System.Console.WriteLine($"{currentPlayer.Name} played {move.Card.GetDisplayName()}");
                    }
                }

                System.Console.WriteLine("\nPress any key to continue...");
                System.Console.ReadKey();
            }
            else
            {
                System.Console.WriteLine("\n┌─────────────────────────────────────┐");
                System.Console.WriteLine("│          YOUR TURN                  │");
                System.Console.WriteLine("└─────────────────────────────────────┘");
                System.Console.WriteLine("1. Play Card");
                System.Console.WriteLine("2. Draw Card");
                System.Console.WriteLine("3. View Game State");
                System.Console.WriteLine("4. Quit Game");
                System.Console.Write("\nSelect action: ");

                var action = System.Console.ReadLine();

                switch (action)
                {
                    case "1":
                        PlayCardAction();
                        break;
                    case "2":
                        DrawCardAction();
                        break;
                    case "3":
                        // Displayed at top
                        break;
                    case "4":
                        _gameState.Phase = GamePhase.Finished;
                        break;
                }
            }
        }

        private void PlayCardAction()
        {
            System.Console.Write("\nEnter card index to play: ");
            if (!int.TryParse(System.Console.ReadLine(), out int cardIndex))
            {
                System.Console.WriteLine("Invalid input.");
                return;
            }

            var player = _gameState.GetPlayer(_currentPlayerId);
            if (cardIndex < 0 || cardIndex >= player.Hand.Count)
            {
                System.Console.WriteLine("Invalid card index.");
                return;
            }

            var card = player.Hand[cardIndex];
            var result = _engine.PlayCard(_currentPlayerId, card);

            if (result.IsSuccess)
            {
                System.Console.WriteLine($"\n✓ You played: {card.GetDisplayName()}");

                // Move to next player for human
                if (_gameState.Phase == GamePhase.Playing)
                {
                    // Find next human player
                    int nextIndex = _gameState.CurrentPlayerIndex;
                    do
                    {
                        nextIndex = (nextIndex + 1) % _gameState.Players.Count;
                    } while (_gameState.Players[nextIndex].IsAI && nextIndex != _gameState.CurrentPlayerIndex);

                    _currentPlayerId = _gameState.Players[nextIndex].Id;
                }
            }
            else
            {
                System.Console.WriteLine($"\n✗ Invalid play: {result.Message}");
            }

            System.Console.WriteLine("\nPress any key to continue...");
            System.Console.ReadKey();
        }

        private void DrawCardAction()
        {
            var result = _engine.DrawCard(_currentPlayerId);

            if (result.IsSuccess)
            {
                System.Console.WriteLine($"\n✓ You drew: {result.DrawnCard.GetDisplayName()}");
                if (result.CanPlay)
                {
                    System.Console.WriteLine("  (This card can be played on your next turn)");
                }
            }
            else
            {
                System.Console.WriteLine($"\n✗ Draw failed: {result.ErrorMessage}");
            }

            // Move to next player
            _currentPlayerId = _gameState.Players[(_gameState.CurrentPlayerIndex + 1) % _gameState.Players.Count].Id;

            System.Console.WriteLine("\nPress any key to continue...");
            System.Console.ReadKey();
        }

        private void DisplayGameOver()
        {
            System.Console.Clear();
            System.Console.WriteLine("╔════════════════════════════════════╗");
            System.Console.WriteLine("║           GAME OVER!               ║");
            System.Console.WriteLine("╚════════════════════════════════════╝\n");

            var winner = _gameState.Players.FirstOrDefault(p => p.Status == PlayerStatus.WonRound);
            if (winner != null)
            {
                System.Console.WriteLine($"🏆 WINNER: {winner.Name}!\n");
            }

            System.Console.WriteLine("Final Scores:");
            foreach (var player in _gameState.Players.OrderByDescending(p => p.Score))
            {
                System.Console.WriteLine($"  {player.Name,-20} | Score: {player.Score,3} | Cards in hand: {player.Hand.Count}");
            }

            System.Console.WriteLine("\nPress any key to return to main menu...");
            System.Console.ReadKey();
        }

        private void RunUnitTests()
        {
            System.Console.Clear();
            System.Console.WriteLine("╔════════════════════════════════════╗");
            System.Console.WriteLine("║      RUNNING UNIT TESTS             ║");
            System.Console.WriteLine("╚════════════════════════════════════╝\n");

            // Run via NUnit
            System.Console.WriteLine("Run tests with: dotnet test UnoGame.Tests");
            System.Console.WriteLine("\nPress any key to continue...");
            System.Console.ReadKey();
        }
    }
}
