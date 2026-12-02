public class LongBoosts
{
    /// <summary>
    /// LongBoosts are Persistent effects that are not common enough to clutter the main Unit Class
    /// </summary>
    internal int Souls = 30; // Increased by SoulTear status effect; Used by SoulrendStrike Spell

    internal void ResetAll()
    {
        Souls = 0;
    }
}