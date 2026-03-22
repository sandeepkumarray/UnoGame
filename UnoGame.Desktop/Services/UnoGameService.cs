using System;
using System.ComponentModel;
using System.Windows;
using UnoGame.Core.AI;
using UnoGame.Core.Engine;
using UnoGame.Core.Factory;
using UnoGame.Core.Models;

namespace UnoGame.Desktop.Services
{
    public class UnoGameService : INotifyPropertyChanged, IDisposable
    {
        private readonly UnoGameEngine _engine;
        private readonly IAIPlayer _aiEngine;
        private readonly ICardFactory _cardFactory;
        private readonly IGameRuleValidator _ruleValidator;
        private GameState? _gameState;

        public GameState GameState
        {
            get => _gameState!;
            private set
            {
                _gameState = value;
                OnPropertyChanged(nameof(GameState));
                OnPropertyChanged(nameof(CurrentCard));
                OnPropertyChanged(nameof(CurrentPlayer));
                OnPropertyChanged(nameof(DrawPileCount));
                OnPropertyChanged(nameof(DiscardPileCount));
            }
        }

        // Convenience properties for binding
        public Card? CurrentCard => _gameState?.CurrentCard;
        public Player? CurrentPlayer => _gameState?.CurrentPlayer;
        public int DrawPileCount => _gameState?.DrawPile.Count ?? 0;
        public int DiscardPileCount => _gameState?.DiscardPile.Count ?? 0;
        public bool IsGameActive => _gameState?.Phase == GamePhase.Playing;
        public bool IsGameFinished => _gameState?.Phase == GamePhase.Finished;

        // Events
        public event PropertyChangedEventHandler? PropertyChanged;
        public event EventHandler? TurnChanged;
        public event EventHandler? GameEnded;
        public event EventHandler<string>? GameEventOccurred;
        public event EventHandler<Card>? CardPlayed;
        public event EventHandler<Card>? CardDrawn;

        public UnoGameService(
            UnoGameEngine engine,
            IAIPlayer aiEngine,
            ICardFactory cardFactory,
            IGameRuleValidator ruleValidator)
        {
            _engine = engine ?? throw new ArgumentNullException(nameof(engine));
            _aiEngine = aiEngine ?? throw new ArgumentNullException(nameof(aiEngine));
            _cardFactory = cardFactory ?? throw new ArgumentNullException(nameof(cardFactory));
            _ruleValidator = ruleValidator ?? throw new ArgumentNullException(nameof(ruleValidator));

            // Subscribe to engine events
            _engine.GameEventRaised += OnEngineGameEvent;
        }

        private void OnEngineGameEvent(object? sender, GameEventArgs e)
        {
            Application.Current?.Dispatcher.Invoke(() =>
            {
                GameEventOccurred?.Invoke(this, e.Message);
            });
        }

        /// <summary>
        /// Initialize and start a new game
        /// </summary>
        public void StartGame(int playerCount, GameVariant mode, AIDifficulty difficulty, string humanPlayerName = "You")
        {
            if (playerCount < 2 || playerCount > 8)
                throw new ArgumentException("Player count must be between 2 and 8", nameof(playerCount));

            var players = new List<Player>();

            // Add human player
            players.Add(new Player("human_1", humanPlayerName, false));

            // Add AI players
            for (int i = 1; i < playerCount; i++)
            {
                players.Add(new Player($"ai_{i}", $"AI Player {i}", true));
            }

            // Map enum to Core.Models.GameVariant
            var variant = mode switch
            {
                GameVariant.Classic => GameVariant.Classic,
                GameVariant.Flip => GameVariant.Flip,
                GameVariant.NoMercy => GameVariant.NoMercy,
                _ => GameVariant.Classic
            };

            // Initialize the game through the engine
            GameState = _engine.InitializeGame(players, variant);

            OnPropertyChanged(nameof(IsGameActive));
            OnPropertyChanged(nameof(IsGameFinished));

            // If first player is AI, trigger their turn
            if (CurrentPlayer?.IsAI == true)
            {
                Task.Run(() => ProcessAITurn(difficulty));
            }
        }

        /// <summary>
        /// Play a card for the specified player
        /// </summary>
        public PlayResult PlayCard(Player player, Card card, CardColor chosenColor)
        {
            if (player == null) throw new ArgumentNullException(nameof(player));
            if (card == null) throw new ArgumentNullException(nameof(card));
            if (_gameState?.Phase != GamePhase.Playing)
                return new PlayResult { IsSuccess = false, Message = "Game is not in playing phase" };
            if (_gameState.CurrentPlayer.Id != player.Id)
                return new PlayResult { IsSuccess = false, Message = "Not this player's turn" };

            var result = _engine.PlayCard(player.Id, card, chosenColor);

            if (result.IsSuccess)
            {
                RefreshGameState();
                CardPlayed?.Invoke(this, card);

                // Check if game ended
                if (_gameState.Phase == GamePhase.Finished)
                {
                    Application.Current?.Dispatcher.Invoke(() =>
                    {
                        GameEnded?.Invoke(this, EventArgs.Empty);
                    });
                }
                else
                {
                    TurnChanged?.Invoke(this, EventArgs.Empty);

                    // If next player is AI, process their turn
                    if (CurrentPlayer?.IsAI == true)
                    {
                        var difficulty = GetCurrentDifficulty();
                        Task.Run(async () =>
                        {
                            await Task.Delay(800); // Brief pause for animation
                            ProcessAITurn(difficulty);
                        });
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Draw a card for the specified player
        /// </summary>
        public DrawResult DrawCard(Player player)
        {
            if (player == null) throw new ArgumentNullException(nameof(player));
            if (_gameState?.Phase != GamePhase.Playing)
                return new DrawResult { IsSuccess = false, ErrorMessage = "Game is not in playing phase" };
            if (_gameState.CurrentPlayer.Id != player.Id)
                return new DrawResult { IsSuccess = false, ErrorMessage = "Not this player's turn" };

            var result = _engine.DrawCard(player.Id);

            if (result.IsSuccess)
            {
                RefreshGameState();

                if (result.DrawnCard != null)
                    CardDrawn?.Invoke(this, result.DrawnCard);

                // Move to next turn after drawing (unless can play immediately)
                if (!result.CanPlay)
                {
                    TurnChanged?.Invoke(this, EventArgs.Empty);

                    // If next player is AI, process their turn
                    if (CurrentPlayer?.IsAI == true)
                    {
                        var difficulty = GetCurrentDifficulty();
                        Task.Run(async () =>
                        {
                            await Task.Delay(500);
                            ProcessAITurn(difficulty);
                        });
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Call UNO for the specified player
        /// </summary>
        public void CallUno(Player player)
        {
            if (player == null || _gameState == null) return;

            // Mark player as having called UNO
            var gamePlayer = _gameState.GetPlayer(player.Id);
            if (gamePlayer != null && gamePlayer.Hand.Count == 1)
            {
                gamePlayer.HasCalledUno = true;
                GameEventOccurred?.Invoke(this, $"{player.Name} called UNO!");
                RefreshGameState();
            }
        }

        /// <summary>
        /// Challenge a Wild Draw Four card
        /// </summary>
        //public bool ChallengeWildDrawFour(Player challenger)
        //{
        //    if (challenger == null || _gameState == null) return false;

        //    var result = _engine.ChallengeWildDrawFour(challenger.Id);
        //    RefreshGameState();
        //    return result;
        //}

        /// <summary>
        /// Get valid cards that can be played
        /// </summary>
        public List<Card> GetValidCards(Player player)
        {
            if (player == null || _gameState == null)
                return new List<Card>();

            return player.Hand
                .Where(card => _ruleValidator.CanPlayCard(card, _gameState.CurrentCard, _gameState.Variant))
                .ToList();
        }

        /// <summary>
        /// Check if a card can be played
        /// </summary>
        public bool CanPlayCard(Card card, Player player)
        {
            if (card == null || player == null || _gameState == null)
                return false;

            return _ruleValidator.CanPlayCard(card, _gameState.CurrentCard, _gameState.Variant);
        }

        /// <summary>
        /// Process AI player turn
        /// </summary>
        private void ProcessAITurn(AIDifficulty difficulty)
        {
            if (_gameState?.CurrentPlayer?.IsAI != true) return;

            var aiDifficulty = difficulty switch
            {
                AIDifficulty.Easy => AIDifficulty.Easy,
                AIDifficulty.Medium => AIDifficulty.Medium,
                AIDifficulty.Hard => AIDifficulty.Hard,
                _ => AIDifficulty.Medium
            };

            var move = _aiEngine.GetNextMove(_gameState, _gameState.CurrentPlayer, aiDifficulty);

            Application.Current?.Dispatcher.Invoke(async () =>
            {
                if (move.Action == AIAction.Draw)
                {
                    var drawResult = DrawCard(_gameState.CurrentPlayer);
                    GameEventOccurred?.Invoke(this, $"{_gameState.CurrentPlayer.Name} drew a card");
                }
                else if (move.Card != null)
                {
                    var playResult = PlayCard(_gameState.CurrentPlayer, move.Card, move.SelectedColor);
                    if (playResult.IsSuccess)
                    {
                        GameEventOccurred?.Invoke(this,
                            $"{_gameState.CurrentPlayer.Name} played {move.Card.GetDisplayName()}");
                    }
                }

                // Small delay before next AI if needed
                await Task.Delay(300);
            });
        }

        /// <summary>
        /// Refresh game state and notify all bindings
        /// </summary>
        private void RefreshGameState()
        {
            OnPropertyChanged(nameof(GameState));
            OnPropertyChanged(nameof(CurrentCard));
            OnPropertyChanged(nameof(CurrentPlayer));
            OnPropertyChanged(nameof(DrawPileCount));
            OnPropertyChanged(nameof(DiscardPileCount));
            OnPropertyChanged(nameof(IsGameActive));
            OnPropertyChanged(nameof(IsGameFinished));
        }

        /// <summary>
        /// Get current difficulty (stored or default)
        /// </summary>
        private AIDifficulty GetCurrentDifficulty()
        {
            // Could be stored in game state or settings
            return AIDifficulty.Medium;
        }

        /// <summary>
        /// Pause the game
        /// </summary>
        public void PauseGame()
        {
            if (_gameState != null)
            {
                _gameState.Phase = GamePhase.Paused;
                OnPropertyChanged(nameof(IsGameActive));
            }
        }

        /// <summary>
        /// Resume the game
        /// </summary>
        public void ResumeGame()
        {
            if (_gameState != null)
            {
                _gameState.Phase = GamePhase.Playing;
                OnPropertyChanged(nameof(IsGameActive));

                // If current player is AI, continue their turn
                if (CurrentPlayer?.IsAI == true)
                {
                    var difficulty = GetCurrentDifficulty();
                    Task.Run(() => ProcessAITurn(difficulty));
                }
            }
        }

        /// <summary>
        /// End the current game
        /// </summary>
        public void EndGame()
        {
            if (_gameState != null)
            {
                _gameState.Phase = GamePhase.Finished;
                OnPropertyChanged(nameof(IsGameActive));
                OnPropertyChanged(nameof(IsGameFinished));
                GameEnded?.Invoke(this, EventArgs.Empty);
            }
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void Dispose()
        {
            _engine.GameEventRaised -= OnEngineGameEvent;
        }
    }
}