using System;

namespace TweaksForTerraria.Common;

/// <summary>
/// The <c>Mod.Call</c> API, kept free of Terraria types:
/// <list type="bullet">
/// <item><c>"AddAccessory", int itemType[, bool fallImmunity = true]</c> returns <c>true</c>.</item>
/// <item><c>"RemoveAccessory", int itemType</c> returns whether it was registered.</item>
/// <item><c>"GrantsLuck", int itemType</c> returns whether the item grants the luck, from any source.</item>
/// <item><c>"GrantsFallImmunity", int itemType</c> returns whether the item negates fall damage.</item>
/// </list>
/// Command names ignore case. Bad arguments throw <see cref="ArgumentException"/> naming the problem.
/// </summary>
public static class HorseshoeCalls
{
    public static object Handle(HorseshoeRegistry registry, object[] args)
    {
        if (args is null || args.Length == 0 || args[0] is not string command)
            throw new ArgumentException("Mod.Call needs a command name string first: AddAccessory, RemoveAccessory, GrantsLuck or GrantsFallImmunity.");

        switch (command.ToLowerInvariant())
        {
            case "addaccessory":
                Expect(args, 2, 3, command);
                bool fall = args.Length < 3 || Bool(args[2], command, "fallImmunity");
                registry.Register(ItemType(args[1], command), fall);
                return true;
            case "removeaccessory":
                Expect(args, 2, 2, command);
                return registry.Unregister(ItemType(args[1], command));
            case "grantsluck":
                Expect(args, 2, 2, command);
                return registry.EffectFor(ItemType(args[1], command)).Luck;
            case "grantsfallimmunity":
                Expect(args, 2, 2, command);
                return registry.EffectFor(ItemType(args[1], command)).FallImmunity;
            default:
                throw new ArgumentException($"Unknown Mod.Call command '{command}'. Use AddAccessory, RemoveAccessory, GrantsLuck or GrantsFallImmunity.");
        }
    }

    private static void Expect(object[] args, int min, int max, string command)
    {
        if (args.Length < min || args.Length > max)
            throw new ArgumentException($"{command} takes {(min == max ? $"{min - 1}" : $"{min - 1} to {max - 1}")} arguments after the command name, got {args.Length - 1}.");
    }

    private static int ItemType(object value, string command) => value switch
    {
        int type => type,
        short type => type,
        _ => throw new ArgumentException($"{command}: itemType must be an int item type, got {value?.GetType().Name ?? "null"}."),
    };

    private static bool Bool(object value, string command, string name) =>
        value is bool b ? b : throw new ArgumentException($"{command}: {name} must be a bool, got {value?.GetType().Name ?? "null"}.");
}
