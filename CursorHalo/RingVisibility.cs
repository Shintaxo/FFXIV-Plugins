namespace CursorHalo;

internal static class RingVisibility
{
    public static bool ShouldShow(bool enabled, bool combatOnly, bool inCombat)
        => enabled && (!combatOnly || inCombat);
}
