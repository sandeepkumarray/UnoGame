namespace UnoGame.Core.Models
{
    /// <summary>
    /// Represents the current state of a game
    /// </summary>
    public class GameState
    {
        public string GameId { get; set; }
        public GameVariant Variant { get; set; }
        public List<Player> Players { get; set; } = new();
        public Deck DrawPile { get; set; }
        public List<Card> DiscardPile { get; set; } = new();
        public int CurrentPlayerIndex { get; set; }
        public PlayDirection Direction { get; set; } = PlayDirection.Clockwise;
        public GamePhase Phase { get; set; } = GamePhase.Lobby;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? StartedAt { get; set; }
        public DateTime? FinishedAt { get; set; }
        public int Round { get; set; } = 1;
        public Dictionary<string, int> RoundScores { get; set; } = new();

        public Card CurrentCard => DiscardPile.Count > 0 ? DiscardPile[^1] : null;

        public Player CurrentPlayer =>
            CurrentPlayerIndex >= 0 && CurrentPlayerIndex < Players.Count
                ? Players[CurrentPlayerIndex]
                : null;

        public int GetPlayerIndex(string playerId)
        {
            return Players.FindIndex(p => p.Id == playerId);
        }

        public Player GetPlayer(string playerId)
        {
            return Players.FirstOrDefault(p => p.Id == playerId);
        }
    }
}
