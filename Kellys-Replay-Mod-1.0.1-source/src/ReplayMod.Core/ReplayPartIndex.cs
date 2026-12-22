namespace ReplayMod.Core;

internal static class ReplayPartIndex
{
    internal static byte ToReplayId(DamageableIndex index)
    {
        if (!index.IsValid || index.Index < 0 || index.Index > byte.MaxValue)
            throw new System.InvalidOperationException("Native damageable index cannot be represented in the replay format");
        return (byte)index.Index;
    }

    internal static bool Matches(DamageableIndex index, byte replayId)
        => index.IsValid && index.Index == replayId;

    internal static bool Matches(DamageableIndex index, short replayId)
        => index.IsValid && index.Index == replayId;
}
