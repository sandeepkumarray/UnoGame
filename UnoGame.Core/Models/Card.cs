namespace UnoGame.Core.Models
{
    /// <summary>
    /// Represents a single UNO card
    /// </summary>
    public class Card
    {
        /// <summary>Card color</summary>
        public CardColor Color { get; set; }

        /// <summary>Card type (Number, Skip, Draw2, etc.)</summary>
        public CardType Type { get; set; }

        /// <summary>
        /// Number value for numeric cards (0-9).
        /// Null for action cards.
        /// </summary>
        public int? Number { get; set; }

        /// <summary>Is this a wild card?</summary>
        public bool IsWild => Color == CardColor.Wild;

        /// <summary>Unique identifier for this card instance</summary>
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public Card()
        {
        }

        public Card(CardColor color, CardType type, int? number = null)
        {
            Color = color;
            Type = type;
            Number = number;
        }

        /// <summary>
        /// Get human-readable representation
        /// </summary>
        public string GetDisplayName()
        {
            var colorName = GetColorName();

            if (Type == CardType.Number)
                return $"{colorName} {Number}";

            return $"{colorName} {GetTypeName()}";
        }

        public string GetColorName() => Color switch
        {
            CardColor.Red => "Red",
            CardColor.Yellow => "Yellow",
            CardColor.Green => "Green",
            CardColor.Blue => "Blue",
            CardColor.Wild => "Wild",
            _ => "Unknown"
        };

        public string GetTypeName() => Type switch
        {
            CardType.Number => Number?.ToString() ?? "?",
            CardType.Skip => "Skip",
            CardType.Reverse => "Reverse",
            CardType.DrawTwo => "+2",
            CardType.Wild => "Wild",
            CardType.DrawFour => "+4",
            CardType.SkipEveryone => "Skip All",
            CardType.Discard => "Discard All",
            CardType.WildDraw10 => "Wild +10",
            CardType.WildReverseDrawFour => "Wild Reverse +4",
            CardType.WildDraw6 => "Wild +6",
            CardType.WildColorRoulette => "Color Roulette",
            CardType.FlipCard => "Flip",
            _ => "Unknown"
        };

        public override string ToString() => GetDisplayName();

        public override bool Equals(object obj)
        {
            return obj is Card card && card.Id == Id;
        }

        public override int GetHashCode() => Id.GetHashCode();
    }
}
