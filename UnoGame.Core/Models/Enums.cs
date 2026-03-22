namespace UnoGame.Core.Models
{
    /// <summary>
    /// Card colors supported across all variants
    /// </summary>
    public enum CardColor
    {
        Red = 0,
        Yellow = 1,
        Green = 2,
        Blue = 3,
        Wild = 4  // Special for wild cards
    }

    /// <summary>
    /// Card types - numbers and action cards
    /// </summary>
    public enum CardType
    {
        // Number cards (0-9)
        Number = 0,

        // Action cards - Classic
        Skip = 1,
        Reverse = 2,
        DrawTwo = 3,
        Wild = 4,
        DrawFour = 5,

        // Action cards - No Mercy specific
        SkipEveryone = 6,
        Discard = 7,
        WildDraw10 = 8,
        WildReverseDrawFour = 9,
        WildDraw6 = 10,
        WildColorRoulette = 11,

        // Flip specific
        FlipCard = 12
    }

    /// <summary>
    /// Game variants with different rulesets
    /// </summary>
    public enum GameVariant
    {
        Classic = 0,
        Flip = 1,
        NoMercy = 2
    }

    /// <summary>
    /// Direction of play
    /// </summary>
    public enum PlayDirection
    {
        Clockwise = 1,
        CounterClockwise = -1
    }

    /// <summary>
    /// Game phase/status
    /// </summary>
    public enum GamePhase
    {
        Lobby = 0,
        Starting = 1,
        Playing = 2,
        Finished = 3,
        Paused = 4
    }

    /// <summary>
    /// Player status in the game
    /// </summary>
    public enum PlayerStatus
    {
        Waiting = 0,
        Active = 1,
        Skipped = 2,
        Drawing = 3,
        WonRound = 4,
        Eliminated = 5,
        Disconnected = 6
    }

    /// <summary>
    /// AI difficulty levels
    /// </summary>
    public enum AIDifficulty
    {
        Easy = 0,
        Medium = 1,
        Hard = 2
    }
}
