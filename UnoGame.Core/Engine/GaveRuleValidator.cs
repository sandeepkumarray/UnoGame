using UnoGame.Core.Models;

namespace UnoGame.Core.Engine
{
    public class GameRuleValidator : IGameRuleValidator
    {
        /// <summary>Validate if a card can be played</summary>
        public ValidationResult ValidatePlay(Card card, Card topCard, GameVariant variant)
        {
            return variant switch
            {
                GameVariant.Classic => ValidateClassicRules(card, topCard),
                GameVariant.Flip => ValidateFlipRules(card, topCard),
                GameVariant.NoMercy => ValidateNoMercyRules(card, topCard),
                _ => ValidationResult.Failure($"Unknown variant: {variant}")
            };
        }

        /// <summary>Check if card can be played (quick check)</summary>
        public bool CanPlayCard(Card card, Card topCard, GameVariant variant)
        {
            return ValidatePlay(card, topCard, variant).IsValid;
        }

        /// <summary>Get all valid moves from hand</summary>
        public List<Card> GetValidMoves(List<Card> hand, Card topCard, GameVariant variant)
        {
            if (topCard == null)
                return hand; // First card of game

            return hand.Where(card => CanPlayCard(card, topCard, variant)).ToList();
        }

        /// <summary>Validate Classic UNO rules</summary>
        private ValidationResult ValidateClassicRules(Card card, Card topCard)
        {
            if (topCard == null)
                return ValidationResult.Success();

            // Wild cards are always valid
            if (card.IsWild)
                return ValidationResult.Success();

            // Must match color or type or number
            if (card.Color == topCard.Color)
                return ValidationResult.Success();

            if (card.Type == topCard.Type && card.Type != CardType.Number)
                return ValidationResult.Success();

            if (card.Type == CardType.Number && topCard.Type == CardType.Number &&
                card.Number == topCard.Number)
                return ValidationResult.Success();

            return ValidationResult.Failure("Card must match color, type, or number");
        }

        /// <summary>Validate UNO Flip rules</summary>
        private ValidationResult ValidateFlipRules(Card card, Card topCard)
        {
            // Flip variant would have additional rules
            // For now, use classic rules
            return ValidateClassicRules(card, topCard);
        }

        /// <summary>Validate UNO No Mercy rules</summary>
        private ValidationResult ValidateNoMercyRules(Card card, Card topCard)
        {
            // No Mercy allows stacking draw cards
            return ValidateClassicRules(card, topCard);
        }
    }

    /// <summary>
    /// Result of validation check
    /// </summary>
    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public string ErrorMessage { get; set; }

        public static ValidationResult Success() => new() { IsValid = true };
        public static ValidationResult Failure(string message) =>
            new() { IsValid = false, ErrorMessage = message };
    }
}
