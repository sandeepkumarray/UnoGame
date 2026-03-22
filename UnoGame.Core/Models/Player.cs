namespace UnoGame.Core.Models
{
    /// <summary>
    /// Represents a player in the game
    /// </summary>
    public class Player
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public List<Card> Hand { get; set; } = new();
        public bool IsAI { get; set; }
        public PlayerStatus Status { get; set; } = PlayerStatus.Waiting;
        public int Score { get; set; }
        public int RoundsWon { get; set; }
        public bool HasCalledUno { get; set; }

        public Player()
        {
        }

        public Player(string id, string name, bool isAI = false)
        {
            Id = id;
            Name = name;
            IsAI = isAI;
        }

        public void AddCard(Card card)
        {
            Hand.Add(card);
        }

        public void AddCards(List<Card> cards)
        {
            Hand.AddRange(cards);
        }

        public bool RemoveCard(Card card)
        {
            return Hand.Remove(card);
        }

        public int GetHandScore()
        {
            int score = 0;
            foreach (var card in Hand)
            {
                score += card.Type switch
                {
                    CardType.Number => card.Number ?? 0,
                    CardType.Skip or CardType.Reverse or CardType.DrawTwo => 20,
                    CardType.Wild or CardType.DrawFour => 50,
                    CardType.SkipEveryone or CardType.Discard => 20,
                    CardType.WildDraw10 or CardType.WildDraw6 => 50,
                    CardType.WildReverseDrawFour => 50,
                    _ => 0
                };
            }
            return score;
        }

        public override string ToString()
        {
            return $"{Name} ({Hand.Count} cards, Score: {Score})";
        }
    }
}
