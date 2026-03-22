using UnoGame.Core.Factory;
using UnoGame.Core.Models;
using UnoGame.Core.AI;

namespace UnoGame.Core.Engine
{
    /// <summary>
    /// Central game engine for UNO
    /// </summary>
    public class UnoGameEngine
    {
        private GameState _gameState;
        private readonly ICardFactory _cardFactory;
        private readonly IGameRuleValidator _ruleValidator;
        private readonly IAIPlayer _aiEngine;

        public GameState State => _gameState;

        public event EventHandler<GameEventArgs> GameEventRaised;

        public UnoGameEngine(
            ICardFactory cardFactory,
            IGameRuleValidator ruleValidator,
            IAIPlayer aiEngine)
        {
            _cardFactory = cardFactory;
            _ruleValidator = ruleValidator;
            _aiEngine = aiEngine;
        }

        /// <summary>Initialize a new game</summary>
        public GameState InitializeGame(List<Player> players, GameVariant variant)
        {
            if (players == null || players.Count < 2 || players.Count > 8)
                throw new ArgumentException("Game requires 2-8 players");

            _gameState = new GameState
            {
                GameId = Guid.NewGuid().ToString(),
                Variant = variant,
                Players = new List<Player>(players),
                DrawPile = _cardFactory.CreateDeck(variant),
                Phase = GamePhase.Starting,
                Round = 1
            };

            DealInitialCards();
            FindValidStartCard();
            StartGame();

            RaiseEvent("Game initialized", GameEventType.GameStarted);
            return _gameState;
        }

        /// <summary>Deal 7 cards to each player</summary>
        private void DealInitialCards()
        {
            foreach (var player in _gameState.Players)
            {
                for (int i = 0; i < 7; i++)
                {
                    player.AddCard(_gameState.DrawPile.Draw());
                }
                player.Status = PlayerStatus.Active;
            }
        }

        /// <summary>Find first valid card to start game</summary>
        private void FindValidStartCard()
        {
            while (_gameState.DrawPile.Count > 0)
            {
                var card = _gameState.DrawPile.Draw();
                _gameState.DiscardPile.Add(card);

                // Skip action cards for starting card
                if (card.Type == CardType.Number)
                    break;
            }
        }

        /// <summary>Start the game</summary>
        private void StartGame()
        {
            _gameState.StartedAt = DateTime.UtcNow;
            _gameState.Phase = GamePhase.Playing;
            _gameState.CurrentPlayerIndex = 0;
        }

        /// <summary>Play a card</summary>
        public PlayResult PlayCard(string playerId, Card card, CardColor selectedColor = CardColor.Red)
        {
            // Validation
            if (_gameState.Phase != GamePhase.Playing)
                return PlayResult.Failure("Game is not in playing phase");

            var player = _gameState.GetPlayer(playerId);
            if (player == null)
                return PlayResult.Failure("Player not found");

            if (_gameState.CurrentPlayer.Id != playerId)
                return PlayResult.Failure("Not your turn");

            if (!player.Hand.Contains(card))
                return PlayResult.Failure("Card not in your hand");

            // Validate move
            var validation = _ruleValidator.ValidatePlay(card, _gameState.CurrentCard, _gameState.Variant);
            if (!validation.IsValid)
                return PlayResult.Failure(validation.ErrorMessage);

            // Execute play
            player.RemoveCard(card);
            _gameState.DiscardPile.Add(card);

            // Handle card effects
            HandleCardEffect(card, selectedColor, player);

            // Check win condition
            if (player.Hand.Count == 0)
            {
                player.Status = PlayerStatus.WonRound;
                _gameState.Phase = GamePhase.Finished;
                _gameState.FinishedAt = DateTime.UtcNow;
                RaiseEvent($"{player.Name} won!", GameEventType.RoundWon);
                return PlayResult.Success($"{player.Name} won the round!");
            }

            // Move to next player
            AdvanceToNextPlayer();

            RaiseEvent($"{player.Name} played {card.GetDisplayName()}", GameEventType.CardPlayed);
            return PlayResult.Success();
        }

        /// <summary>Draw a card</summary>
        public DrawResult DrawCard(string playerId)
        {
            var player = _gameState.GetPlayer(playerId);
            if (player == null)
                return DrawResult.Failure("Player not found");

            if (_gameState.DrawPile.Count == 0)
                ResuffleDeck();

            var card = _gameState.DrawPile.Draw();
            player.AddCard(card);

            var canPlay = _ruleValidator.CanPlayCard(card, _gameState.CurrentCard, _gameState.Variant);

            if (!canPlay)
            {
                AdvanceToNextPlayer();
            }

            RaiseEvent($"{player.Name} drew a card", GameEventType.CardDrawn);
            return DrawResult.Success(card, canPlay);
        }

        /// <summary>Handle special card effects</summary>
        private void HandleCardEffect(Card card, CardColor selectedColor, Player playingPlayer)
        {
            switch (card.Type)
            {
                case CardType.Skip:
                    AdvanceToNextPlayer(); // Skip next player
                    break;

                case CardType.Reverse:
                    _gameState.Direction = _gameState.Direction == PlayDirection.Clockwise
                        ? PlayDirection.CounterClockwise
                        : PlayDirection.Clockwise;
                    if (_gameState.Players.Count == 2)
                        AdvanceToNextPlayer(); // With 2 players, reverse acts like skip
                    break;

                case CardType.DrawTwo:
                    AdvanceToNextPlayer();
                    var nextPlayer = _gameState.CurrentPlayer;
                    nextPlayer.AddCards(_gameState.DrawPile.DrawMultiple(2));
                    AdvanceToNextPlayer();
                    break;

                case CardType.DrawFour:
                case CardType.Wild:
                    // Wild card - color selection already provided
                    break;

                case CardType.SkipEveryone:
                    // Skip all other players
                    foreach (var player in _gameState.Players)
                    {
                        if (player.Id != playingPlayer.Id)
                            player.Status = PlayerStatus.Skipped;
                    }
                    break;

                case CardType.Discard:
                    // No Mercy: Discard all cards of same color
                    break;

                case CardType.WildDraw10:
                    AdvanceToNextPlayer();
                    _gameState.CurrentPlayer.AddCards(_gameState.DrawPile.DrawMultiple(10));
                    AdvanceToNextPlayer();
                    break;
            }
        }

        /// <summary>Move to next player</summary>
        private void AdvanceToNextPlayer()
        {
            int nextIndex = _gameState.CurrentPlayerIndex;

            if (_gameState.Direction == PlayDirection.Clockwise)
                nextIndex = (nextIndex + 1) % _gameState.Players.Count;
            else
                nextIndex = (nextIndex - 1 + _gameState.Players.Count) % _gameState.Players.Count;

            _gameState.CurrentPlayerIndex = nextIndex;

            // Skip disconnected or eliminated players
            while (_gameState.CurrentPlayer.Status == PlayerStatus.Disconnected ||
                   _gameState.CurrentPlayer.Status == PlayerStatus.Eliminated)
            {
                if (_gameState.Direction == PlayDirection.Clockwise)
                    nextIndex = (nextIndex + 1) % _gameState.Players.Count;
                else
                    nextIndex = (nextIndex - 1 + _gameState.Players.Count) % _gameState.Players.Count;

                _gameState.CurrentPlayerIndex = nextIndex;
            }
        }

        /// <summary>Reshuffle discard pile into draw pile</summary>
        private void ResuffleDeck()
        {
            if (_gameState.DiscardPile.Count <= 1)
                throw new InvalidOperationException("Not enough cards to reshuffle");

            var lastCard = _gameState.DiscardPile[^1];
            var cardsToReshuffle = _gameState.DiscardPile
                .Take(_gameState.DiscardPile.Count - 1)
                .ToList();

            _gameState.DrawPile.AddCards(cardsToReshuffle);
            _gameState.DrawPile.Shuffle();
            _gameState.DiscardPile.Clear();
            _gameState.DiscardPile.Add(lastCard);

            RaiseEvent("Deck reshuffled", GameEventType.DeckReshuffled);
        }

        private void RaiseEvent(string message, GameEventType type)
        {
            GameEventRaised?.Invoke(this, new GameEventArgs { Message = message, Type = type });
        }
    }

    public class PlayResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }

        public static PlayResult Success(string message = "Play successful") =>
            new() { IsSuccess = true, Message = message };

        public static PlayResult Failure(string message) =>
            new() { IsSuccess = false, Message = message };
    }

    public class DrawResult
    {
        public bool IsSuccess { get; set; }
        public Card DrawnCard { get; set; }
        public bool CanPlay { get; set; }
        public string ErrorMessage { get; set; }

        public static DrawResult Success(Card card, bool canPlay) =>
            new() { IsSuccess = true, DrawnCard = card, CanPlay = canPlay };

        public static DrawResult Failure(string message) =>
            new() { IsSuccess = false, ErrorMessage = message };
    }

    public enum GameEventType
    {
        GameStarted,
        CardPlayed,
        CardDrawn,
        RoundWon,
        DeckReshuffled,
        PlayerJoined,
        PlayerLeft,
        InvalidPlay
    }

    public class GameEventArgs : EventArgs
    {
        public string Message { get; set; }
        public GameEventType Type { get; set; }
    }
}
