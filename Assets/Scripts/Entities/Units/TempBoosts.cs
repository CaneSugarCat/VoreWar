public class TempBoosts
{
    /// <summary>
    /// Tempboosts are temporary, adjusted in, or removed after a tactical battle.
    /// They are usually reset or reevaluated at the start of battle.
    /// </summary>
    internal int HealthBoost = 0;
    internal int ManaBoost = 0;

    internal int ExtraAttacks = 0;
    internal int MistyStepUses = 0;
    

    internal void ResetAll()
    {
        HealthBoost = 0;
        ManaBoost = 0;
        ExtraAttacks = 0;
        MistyStepUses = 0;
    }
    internal int ModifyExtraAttacks(int amnt)
    {
        ExtraAttacks += amnt;
        if (ExtraAttacks < 0)
            ExtraAttacks = 0;
        return ExtraAttacks;
    }
}