using Terraria.ModLoader;
using TweaksForTerraria.Common;

namespace TweaksForTerraria;

public sealed class TweaksForTerraria : Mod
{
    /// <summary>See <see cref="HorseshoeCalls"/> for the accessory commands.</summary>
    public override object Call(params object[] args) => HorseshoeCalls.Handle(HorseshoeSystem.Registry, args);
}
