using Terraria.ModLoader;
using TerrariaTweaks.Common;

namespace TerrariaTweaks;

public sealed class TerrariaTweaks : Mod
{
    /// <summary>See <see cref="HorseshoeCalls"/> for the accessory commands.</summary>
    public override object Call(params object[] args) => HorseshoeCalls.Handle(HorseshoeSystem.Registry, args);

    public override void Unload() => HorseshoeSystem.Registry.Clear();
}
