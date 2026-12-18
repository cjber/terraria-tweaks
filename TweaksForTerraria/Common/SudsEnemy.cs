using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TweaksForTerraria.Content.Buffs;

namespace TweaksForTerraria.Common;

/// <summary>
/// Enemies on Slick Soap: a non-boss enemy standing on it stays Lathered and, once hit, keeps sliding in the
/// direction it was thrown instead of stopping at once.
/// </summary>
public sealed class SudsEnemy : GlobalNPC
{
    private const int LatherRefreshTicks = 120;

    public override bool InstancePerEntity => true;

    private int slideTicks;
    private float slideVelocity;
    private bool slidePending;

    public override void HitEffect(NPC npc, NPC.HitInfo hit)
    {
        if (Eligible(npc))
            slidePending = true;
    }

    public override void PostAI(NPC npc)
    {
        if (!Eligible(npc))
        {
            slideTicks = 0;
            slidePending = false;
            return;
        }

        if (slidePending)
        {
            slidePending = false;
            if (npc.velocity.X != 0f)
            {
                slideTicks = SudsRink.EnemySlideTicks;
                slideVelocity = npc.velocity.X;
            }
        }

        if (slideTicks > 0 && npc.velocity.Y == 0f)
        {
            slideTicks--;
            npc.velocity.X = slideVelocity;
            slideVelocity = SudsRink.SlideStep(slideVelocity);
            if (slideVelocity == 0f)
                slideTicks = 0;
        }

        int lathered = ModContent.BuffType<Lathered>();
        if (Main.netMode != NetmodeID.MultiplayerClient)
        {
            int index = npc.FindBuffIndex(lathered);
            if (index == -1 || npc.buffTime[index] < LatherRefreshTicks / 2)
                npc.AddBuff(lathered, LatherRefreshTicks);
        }
    }

    private static bool Eligible(NPC npc) =>
        npc.active && !npc.friendly && !npc.boss && !npc.noGravity && !npc.dontTakeDamage
        && SudsTiles.IsStandingOnSlick(npc.position, npc.width, npc.height);
}
