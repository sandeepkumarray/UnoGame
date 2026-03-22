using UnoGame.Core.Engine;
using UnoGame.Core.Models;

namespace UnoGame.Core.AI
{
    public class AIPlayerEngine : IAIPlayer
    {
        private readonly IGameRuleValidator _ruleValidator;
        private readonly Random _random = new();

        public AIPlayerEngine(IGameRuleValidator ruleValidator)
        {
            _ruleValidator = ruleValidator;
        }

        public AIMove GetNextMove(GameState gameState, Player aiPlayer, AIDifficulty difficulty)
        {
            var validMoves = _ruleValidator.GetValidMoves(
                aiPlayer.Hand,
                gameState.CurrentCard,
                gameState.Variant);

            if (validMoves.Count == 0)
                return new AIMove { Action = AIAction.Draw };

            return difficulty switch
            {
                AIDifficulty.Easy => GetRandomMove(validMoves),
                AIDifficulty.Medium => GetMediumMove(validMoves, aiPlayer, gameState),
                AIDifficulty.Hard => GetHardMove(validMoves, aiPlayer, gameState),
                _ => GetRandomMove(validMoves)
            };
        }

        private AIMove GetRandomMove(List<Card> validMoves)
        {
            var card = validMoves[_random.Next(validMoves.Count)];
            return new AIMove { Action = AIAction.Play, Card = card };
        }

        private AIMove GetMediumMove(List<Card> validMoves, Player aiPlayer, GameState gameState)
        {
            // Prefer action cards and cards matching hand majority color
            var actionCards = validMoves
                .Where(c => c.Type != CardType.Number)
                .ToList();

            if (actionCards.Any())
                return new AIMove
                {
                    Action = AIAction.Play,
                    Card = actionCards[_random.Next(actionCards.Count)]
                };

            // Play lowest numbered card
            var numericCards = validMoves
                .Where(c => c.Type == CardType.Number)
                .OrderBy(c => c.Number)
                .ToList();

            return new AIMove { Action = AIAction.Play, Card = numericCards.First() };
        }

        private AIMove GetHardMove(List<Card> validMoves, Player aiPlayer, GameState gameState)
        {
            // Winning move
            if (aiPlayer.Hand.Count == 1 && validMoves.Contains(aiPlayer.Hand[0]))
                return new AIMove { Action = AIAction.Play, Card = aiPlayer.Hand[0] };

            // Prefer action cards
            var actionCards = validMoves
                .Where(c => c.Type != CardType.Number)
                .OrderByDescending(c => GetCardValue(c))
                .ToList();

            if (actionCards.Any())
                return new AIMove
                {
                    Action = AIAction.Play,
                    Card = actionCards.First()
                };

            // Play card matching opponent hand color frequency
            var colorFrequency = AnalyzeOpponentHands(gameState);
            var bestCard = validMoves
                .OrderBy(c => colorFrequency.GetValueOrDefault(c.Color, 0))
                .First();

            return new AIMove { Action = AIAction.Play, Card = bestCard };
        }

        private int GetCardValue(Card card)
        {
            return card.Type switch
            {
                CardType.DrawFour => 50,
                CardType.Wild => 50,
                CardType.DrawTwo => 30,
                CardType.Skip => 25,
                CardType.Reverse => 25,
                _ => 0
            };
        }

        private Dictionary<CardColor, int> AnalyzeOpponentHands(GameState gameState)
        {
            var colorFrequency = new Dictionary<CardColor, int>();

            foreach (var player in gameState.Players)
            {
                foreach (var card in player.Hand)
                {
                    if (!colorFrequency.ContainsKey(card.Color))
                        colorFrequency[card.Color] = 0;
                    colorFrequency[card.Color]++;
                }
            }

            return colorFrequency;
        }
    }

    public class AIMove
    {
        public AIAction Action { get; set; }
        public Card Card { get; set; }
        public CardColor SelectedColor { get; set; } = CardColor.Red;
    }

    public enum AIAction
    {
        Play,
        Draw,
        Challenge
    }
}
