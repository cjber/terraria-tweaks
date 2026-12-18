namespace TweaksForTerraria.Common;

/// <summary>
/// Tracks the last tier announced in chat so reopening the reforge menu at the same tier stays quiet.
/// Pure logic so the menu behavior can be tested without tModLoader loaded.
/// </summary>
public sealed class TierAnnouncementTracker
{
    public int LastAnnouncedTier { get; private set; } = -1;

    public void Reset()
    {
        LastAnnouncedTier = -1;
    }

    /// <summary>Returns true once for each valid tier in turn, including the first observed tier.</summary>
    public bool Observe(int tier)
    {
        if (tier < 0 || tier > PrefixProgression.MaxTier || tier == LastAnnouncedTier)
        {
            return false;
        }

        LastAnnouncedTier = tier;
        return true;
    }
}
