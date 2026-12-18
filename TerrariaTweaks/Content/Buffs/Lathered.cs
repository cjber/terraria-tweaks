using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TerrariaTweaks.Content.Buffs;

/// <summary>Soap-slick enemy: Slide Strikes hit it harder and throw it further.</summary>
public sealed class Lathered : ModBuff
{
    public override void SetStaticDefaults()
    {
        Main.debuff[Type] = true;
        BuffID.Sets.NurseCannotRemoveDebuff[Type] = false;
    }

    public override void Update(NPC npc, ref int buffIndex)
    {
        if (Main.rand.NextBool(12))
        {
            Dust dust = Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.BubbleBurst_White, 0f, -0.6f, 0, default, 1.2f);
            dust.noGravity = true;
        }
    }
}
