using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using TweaksForTerraria.Common;

namespace TweaksForTerraria.Content.Buffs;

/// <summary>Chained Slide Strikes build stacks; each adds Slide Strike damage and top speed.</summary>
public sealed class Momentum : ModBuff
{
    public override void SetStaticDefaults()
    {
        Main.buffNoSave[Type] = true;
        Main.buffNoTimeDisplay[Type] = true;
    }

    public override void Update(Player player, ref int buffIndex)
    {
        if (player.whoAmI == Main.myPlayer && player.GetModPlayer<SoapyPlayer>().MomentumStacks == 0)
        {
            player.DelBuff(buffIndex);
            buffIndex--;
        }
    }

    public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare)
    {
        int stacks = Main.LocalPlayer.GetModPlayer<SoapyPlayer>().MomentumStacks;
        buffName = Language.GetTextValue("Mods.TweaksForTerraria.Buffs.Momentum.Name", stacks, SudsRink.MaxMomentumStacks);
        tip = Language.GetTextValue(
            "Mods.TweaksForTerraria.Buffs.Momentum.Stacks",
            (int)System.MathF.Round(stacks * SudsRink.DamagePerStack * 100f),
            (int)(stacks * SudsRink.MphPerStack));
    }
}
