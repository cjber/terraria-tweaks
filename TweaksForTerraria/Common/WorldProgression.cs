using Terraria;

namespace TweaksForTerraria.Common;

/// <summary>Reads Terraria's world flags into the pure progression state.</summary>
public static class WorldProgression
{
    public static ProgressionState Current()
    {
        bool preHardmodeBoss =
            NPC.downedSlimeKing ||
            NPC.downedBoss1 ||
            NPC.downedBoss2 ||
            NPC.downedBoss3 ||
            NPC.downedQueenBee ||
            NPC.downedDeerclops;

        bool mechanicalBoss =
            NPC.downedMechBoss1 ||
            NPC.downedMechBoss2 ||
            NPC.downedMechBoss3 ||
            NPC.downedMechBossAny;

        bool lateBoss =
            NPC.downedQueenSlime ||
            NPC.downedPlantBoss ||
            NPC.downedGolemBoss ||
            NPC.downedFishron ||
            NPC.downedEmpressOfLight ||
            NPC.downedMartians ||
            NPC.downedAncientCultist ||
            NPC.downedMoonlord;

        return new ProgressionState(preHardmodeBoss, Main.hardMode, mechanicalBoss, lateBoss);
    }
}
