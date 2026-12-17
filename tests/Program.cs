using System.Numerics;
using TerrariaTweaks.Common;

var failures = 0;
var passed = 0;

void Check(string name, bool condition)
{
    if (condition)
    {
        passed++;
        return;
    }
    failures++;
    Console.WriteLine($"FAIL {name}");
}

void CheckInt(string name, int actual, int expected)
{
    Check($"{name}: expected {expected}, got {actual}", actual == expected);
}

void CheckBool(string name, bool actual, bool expected) => Check($"{name}: expected {expected}, got {actual}", actual == expected);

void CheckText(string name, string actual, string expected) =>
    Check($"{name}: expected \"{expected}\", got \"{actual}\"", actual == expected);

void CheckFloat(string name, float actual, float expected, float tolerance = 0.0001f) =>
    Check($"{name}: expected {expected}, got {actual}", MathF.Abs(actual - expected) <= tolerance);

void CheckClose(string name, float actual, float expected) =>
    Check($"{name}: expected {expected}, got {actual}", Math.Abs(actual - expected) < 0.0001f);

void Throws<T>(string name, Action action) where T : Exception
{
    try
    {
        action();
        Check(name, false);
    }
    catch (T)
    {
        Check(name, true);
    }
}

// Master Ninja Gear dash i-frames.
const int Gear = DashIFrames.MasterNinjaGearItemId;
const int Tabi = DashIFrames.TabiItemId;
const int Ninja = DashIFrames.NinjaDashType;

CheckBool("gear id matches Master Ninja Gear", DashIFrames.IsMasterNinjaGear(Gear), true);
CheckBool("Tabi is not treated as Master Ninja Gear", DashIFrames.IsMasterNinjaGear(Tabi), false);
CheckBool("gear triggers by default", DashIFrames.IsTriggerAccessory(Gear, false), true);
CheckBool("Tabi is off by default", DashIFrames.IsTriggerAccessory(Tabi, false), false);
CheckBool("Tabi triggers when enabled", DashIFrames.IsTriggerAccessory(Tabi, true), true);
CheckBool("unrelated accessory does not trigger", DashIFrames.IsTriggerAccessory(53, true), false);
CheckBool("finds gear in accessory list", DashIFrames.WearsTriggerAccessory(new[] { 53, 4346, Gear, 4056 }, false), true);
CheckBool("no gear in accessory list", DashIFrames.WearsTriggerAccessory(new[] { 53, 4346, 4056 }, false), false);
CheckBool("Tabi list ignores Tabi by default", DashIFrames.WearsTriggerAccessory(new[] { 53, Tabi, 4056 }, false), false);
CheckBool("Tabi list finds Tabi when enabled", DashIFrames.WearsTriggerAccessory(new[] { 53, Tabi, 4056 }, true), true);
CheckBool("empty accessory list", DashIFrames.WearsTriggerAccessory(Array.Empty<int>(), true), false);
CheckBool("null accessory list", DashIFrames.WearsTriggerAccessory(null!, true), false);

CheckBool("active ninja dash", DashIFrames.IsDashActive(true, false, -1, Ninja, Ninja, false), true);
CheckBool("missing trigger blocks immunity", DashIFrames.IsDashActive(false, false, -1, Ninja, Ninja, false), false);
CheckBool("mounted blocks immunity", DashIFrames.IsDashActive(true, true, -1, Ninja, Ninja, false), false);
CheckBool("idle player is not dashing", DashIFrames.IsDashActive(true, false, 0, 0, Ninja, false), false);
CheckBool("Shield of Cthulhu dash is ignored", DashIFrames.IsDashActive(true, false, -1, 2, 2, false), false);
CheckBool("Solar Flare dash is ignored", DashIFrames.IsDashActive(true, false, -1, 3, 3, false), false);
CheckBool("Crystal Assassin dash is ignored", DashIFrames.IsDashActive(true, false, -1, 5, 5, false), false);
CheckBool("other dashes can be enabled", DashIFrames.IsDashActive(true, false, -1, 2, 2, true), true);
CheckBool("other dashes still need a trigger", DashIFrames.IsDashActive(false, false, -1, 2, 2, true), false);
CheckBool("other dashes still blocked when mounted", DashIFrames.IsDashActive(true, true, -1, 2, 2, true), false);
CheckBool("other dashes still need an active dash", DashIFrames.IsDashActive(true, false, 0, 0, 2, true), false);
CheckBool("ninja dash still works in other-dash mode", DashIFrames.IsDashActive(true, false, -1, Ninja, Ninja, true), true);

CheckInt("clamp low", DashIFrames.ClampTicks(-10), DashIFrames.MinTicks);
CheckInt("clamp high", DashIFrames.ClampTicks(999), DashIFrames.MaxTicks);
CheckInt("clamp keeps valid", DashIFrames.ClampTicks(25), 25);
CheckInt("default duration is 20 ticks", DashIFrames.DefaultTicks, 20);
CheckInt("negative dash tick grants nothing", DashIFrames.GrantOnDashTick(-1, 20), 0);
CheckInt("first dash tick grants full duration", DashIFrames.GrantOnDashTick(0, 20), 20);
CheckInt("middle of window counts down", DashIFrames.GrantOnDashTick(7, 20), 13);
CheckInt("last tick of window grants 1", DashIFrames.GrantOnDashTick(19, 20), 1);
CheckInt("tick after window grants nothing", DashIFrames.GrantOnDashTick(20, 20), 0);
CheckInt("duration clamps low", DashIFrames.GrantOnDashTick(4, 0), 1);
CheckInt("duration clamps high", DashIFrames.GrantOnDashTick(0, 500), DashIFrames.MaxTicks);
CheckInt("no existing immunity takes grant", DashIFrames.CombineImmuneTime(0, 20), 20);
CheckInt("existing longer immunity is kept", DashIFrames.CombineImmuneTime(90, 20), 90);
CheckInt("existing shorter immunity is raised", DashIFrames.CombineImmuneTime(5, 20), 20);
CheckInt("equal immunity stays", DashIFrames.CombineImmuneTime(20, 20), 20);

int tick = 0;
CheckInt("first dashing tick grants full window", DashIFrames.NextGrant(true, true, ref tick, 20), 20);
CheckInt("dash tick advanced", tick, 1);
CheckInt("second dashing tick counts down", DashIFrames.NextGrant(true, true, ref tick, 20), 19);
CheckInt("disabled mid-dash grants nothing", DashIFrames.NextGrant(true, false, ref tick, 20), 0);
CheckInt("disabled tick still advances the window", tick, 3);
CheckInt("re-enabled mid-dash keeps the remaining window", DashIFrames.NextGrant(true, true, ref tick, 20), 17);
CheckInt("ending the dash resets the window", DashIFrames.NextGrant(false, true, ref tick, 20), 0);
CheckInt("dash tick is zero after dash", tick, 0);

int immuneTime = 0;
int grantedTicks = 0;
tick = 0;
for (int frame = 0; frame < 30; frame++)
{
    if (immuneTime > 0)
        immuneTime--;
    int grant = DashIFrames.NextGrant(true, true, ref tick, 20);
    if (grant > 0)
    {
        immuneTime = DashIFrames.CombineImmuneTime(immuneTime, grant);
        grantedTicks++;
    }
    if (frame < 20)
        Check($"dash tick {frame} is immune", immuneTime > 0);
    else
        Check($"dash tick {frame} is not immune", immuneTime <= 0);
}
CheckInt("immune for 20 ticks", grantedTicks, 20);

// Converted ammo effects.
Check("shadowflame bow converts ichor arrow", AmmoEffectTable.IsConversion(1334, 495, out var ichor));
CheckInt("ichor arrow conversion profile maps to ammo", ichor.AmmoItemId, 1334);
CheckBool("shadowflame bow firing ichor arrow directly is not a conversion", AmmoEffectTable.IsConversion(1334, 278, out _), false);
CheckBool("wooden arrow to bone arrow has no effect profile", AmmoEffectTable.IsConversion(40, 117, out _), false);
CheckBool("unknown modded ammo is ignored", AmmoEffectTable.IsConversion(99999, 495, out _), false);

Check("flaming arrow converts with fire debuff", AmmoEffectTable.IsConversion(41, 117, out var flaming));
CheckInt("flaming arrow debuff count", flaming.Debuffs.Count, 1);
CheckInt("flaming arrow roll 0 grants on fire", AmmoEffectTable.DebuffDuration(flaming.Debuffs[0], 0), 180);
CheckInt("flaming arrow roll 1 misses", AmmoEffectTable.DebuffDuration(flaming.Debuffs[0], 1), 0);
CheckInt("flaming arrow roll 2 misses", AmmoEffectTable.DebuffDuration(flaming.Debuffs[0], 2), 0);
Check("unholy arrow converts with pierce 5", AmmoEffectTable.IsConversion(47, 117, out var unholy));
CheckInt("unholy arrow pierce", unholy.Pierce, 5);
Check("jester arrow converts with infinite pierce", AmmoEffectTable.IsConversion(51, 357, out var jester));
CheckInt("jester arrow pierce", jester.Pierce, -1);
Check("hellfire arrow converts with explosion", AmmoEffectTable.IsConversion(265, 117, out var hellfire));
Check("hellfire arrow explodes", hellfire.Explosion);
CheckInt("hellfire arrow explosion size", hellfire.ExplosionSize, 64);
Check("hellfire arrow forces single hit", hellfire.ForceSingleHitExplosion);
Check("holy arrow converts with star", AmmoEffectTable.IsConversion(516, 495, out var holy));
Check("holy arrow spawns star", holy.HolyStar);
Check("cursed arrow converts with cursed flames", AmmoEffectTable.IsConversion(545, 117, out var cursedArrow));
CheckInt("cursed arrow debuff duration", AmmoEffectTable.DebuffDuration(cursedArrow.Debuffs[0], 0), 420);
Check("frostburn arrow converts with frostburn", AmmoEffectTable.IsConversion(988, 117, out var frostburn));
CheckInt("frostburn roll 0 grants 180", AmmoEffectTable.DebuffDuration(frostburn.Debuffs[0], 0), 180);
CheckInt("frostburn roll 1 misses", AmmoEffectTable.DebuffDuration(frostburn.Debuffs[0], 1), 0);
Check("chlorophyte arrow converts with bounce and homing", AmmoEffectTable.IsConversion(1235, 357, out var chlorophyteArrow));
CheckInt("chlorophyte arrow bounce count", chlorophyteArrow.TileBounces, 3);
Check("chlorophyte arrow first bounce damage", chlorophyteArrow.FirstBounceDamage66);
Check("chlorophyte arrow homes after bounce", chlorophyteArrow.HomingAfterBounce);
CheckBool("chlorophyte arrow is not continuous homing", chlorophyteArrow.Homing, false);
Check("ichor arrow converts", AmmoEffectTable.IsConversion(1334, 117, out var ichorArrow));
CheckInt("ichor arrow debuff", AmmoEffectTable.DebuffDuration(ichorArrow.Debuffs[0], 0), 600);
Check("venom arrow converts", AmmoEffectTable.IsConversion(1341, 495, out var venomArrow));
CheckInt("venom arrow duration", AmmoEffectTable.DebuffDuration(venomArrow.Debuffs[0], 0), 600);
Check("bone arrow converts with pierce 2", AmmoEffectTable.IsConversion(3003, 117, out var bone));
CheckInt("bone arrow pierce", bone.Pierce, 2);
Check("luminite arrow converts with trail", AmmoEffectTable.IsConversion(3568, 117, out var luminiteArrow));
CheckInt("luminite arrow pierce", luminiteArrow.Pierce, 4);
Check("luminite arrow trail", luminiteArrow.LunarTrail);

Check("meteor shot converts with pierce and bounce", AmmoEffectTable.IsConversion(234, 968, out var meteor));
CheckInt("meteor shot pierce", meteor.Pierce, 2);
CheckInt("meteor shot bounces", meteor.TileBounces, 1);
Check("crystal bullet converts with shards", AmmoEffectTable.IsConversion(515, 968, out var crystal));
Check("crystal bullet shards", crystal.CrystalShards);
CheckInt("crystal bullet shard count", crystal.CrystalShardCount, 3);
Check("cursed bullet converts", AmmoEffectTable.IsConversion(546, 968, out var cursedBullet));
CheckInt("cursed bullet duration", AmmoEffectTable.DebuffDuration(cursedBullet.Debuffs[0], 0), 420);
Check("chlorophyte bullet converts with homing", AmmoEffectTable.IsConversion(1179, 968, out var chlorophyteBullet));
Check("chlorophyte bullet homes", chlorophyteBullet.Homing);
Check("high velocity bullet converts with pierce 3", AmmoEffectTable.IsConversion(1302, 968, out var highVelocity));
CheckInt("high velocity bullet pierce", highVelocity.Pierce, 3);
CheckInt("high velocity bullet extra updates", highVelocity.ExtraUpdates, 7);
Check("ichor bullet converts", AmmoEffectTable.IsConversion(1335, 968, out var ichorBullet));
CheckInt("ichor bullet duration", AmmoEffectTable.DebuffDuration(ichorBullet.Debuffs[0], 0), 600);
Check("venom bullet converts", AmmoEffectTable.IsConversion(1342, 968, out var venomBullet));
CheckInt("venom bullet duration", AmmoEffectTable.DebuffDuration(venomBullet.Debuffs[0], 0), 600);
Check("nano bullet converts with bounce", AmmoEffectTable.IsConversion(1350, 968, out var nano));
CheckInt("nano bullet bounces", nano.TileBounces, 1);
Check("nano bullet homes after bounce", nano.HomingAfterBounce);
Check("nano confused roll 0 long", AmmoEffectTable.DebuffDuration(nano.Debuffs[0], 0) == 180);
CheckInt("nano confused roll 1 short", AmmoEffectTable.DebuffDuration(nano.Debuffs[0], 1), 60);
CheckInt("nano confused roll 2 short", AmmoEffectTable.DebuffDuration(nano.Debuffs[0], 2), 60);
Check("explosive bullet converts with explosion", AmmoEffectTable.IsConversion(1351, 968, out var explosive));
Check("explosive bullet explodes", explosive.Explosion);
CheckInt("explosive bullet explosion size", explosive.ExplosionSize, 80);
CheckBool("explosive bullet does not force single hit", explosive.ForceSingleHitExplosion, false);
Check("golden bullet converts with midas", AmmoEffectTable.IsConversion(1352, 968, out var golden));
CheckInt("golden bullet duration", AmmoEffectTable.DebuffDuration(golden.Debuffs[0], 0), 120);
Check("luminite bullet converts with infinite pierce", AmmoEffectTable.IsConversion(3567, 968, out var luminiteBullet));
CheckInt("luminite bullet pierce", luminiteBullet.Pierce, -1);
Check("luminite bullet decays damage per hit", luminiteBullet.DamageDecayPerHit);

CheckBool("party bullet has no profile", AmmoEffectTable.TryGet(1349, out _), false);
CheckBool("silver bullet has no profile", AmmoEffectTable.TryGet(278, out _), false);
CheckBool("endless quiver has no profile", AmmoEffectTable.TryGet(3103, out _), false);
CheckBool("shimmer arrow has no profile", AmmoEffectTable.TryGet(5348, out _), false);
CheckBool("ammo that converts to same projectile is skipped", AmmoEffectTable.IsConversion(1334, 278, out _), false);

CheckInt("pierce merges stronger ammo", AmmoEffectTable.MergePierce(1, 5), 5);
CheckInt("pierce keeps stronger projectile", AmmoEffectTable.MergePierce(6, 5), 6);
CheckInt("infinite ammo pierce wins", AmmoEffectTable.MergePierce(6, -1), -1);
CheckInt("infinite projectile pierce wins", AmmoEffectTable.MergePierce(-1, 5), -1);
CheckInt("no ammo pierce keeps projectile", AmmoEffectTable.MergePierce(3, 0), 3);
CheckFloat("turn toward positive angle clamps", AmmoEffectTable.TurnToward(0f, 1f, 0.1f), 0.1f);
CheckFloat("turn toward negative angle clamps", AmmoEffectTable.TurnToward(0f, -1f, 0.1f), -0.1f);
CheckFloat("turn toward within step", AmmoEffectTable.TurnToward(0.5f, 0.52f, 0.1f), 0.52f);
CheckFloat("turn wraps across pi", AmmoEffectTable.TurnToward(3.1f, -3.1f, 0.1f), 3.1831853f);
CheckFloat("turn aligned stays", AmmoEffectTable.TurnToward(1.25f, 1.25f, 0.1f), 1.25f);

foreach (AmmoEffectProfile profile in AmmoEffectTable.All)
{
    CheckBool($"ammo {profile.AmmoItemId} is not converted to its own projectile",
        AmmoEffectTable.IsConversion(profile.AmmoItemId, profile.BaseProjectileId, out _), false);
    CheckBool($"ammo {profile.AmmoItemId} converts to another projectile",
        AmmoEffectTable.IsConversion(profile.AmmoItemId, 495, out _), profile.BaseProjectileId != 495);
}

Check("no effect flags remove debuffs", AmmoEffectTable.Restrict(ichorArrow, AmmoEffectFlags.None).Debuffs.Count == 0);
Check("debuff flag keeps debuffs", AmmoEffectTable.Restrict(ichorArrow, AmmoEffectFlags.Debuffs).Debuffs.Count == 1);
CheckInt("debuff flag removes piercing", AmmoEffectTable.Restrict(unholy, AmmoEffectFlags.Debuffs).Pierce, 0);
CheckInt("piercing flag keeps piercing", AmmoEffectTable.Restrict(unholy, AmmoEffectFlags.Piercing).Pierce, 5);
CheckInt("piercing flag removes movement", AmmoEffectTable.Restrict(meteor, AmmoEffectFlags.Piercing).TileBounces, 0);
Check("movement flag keeps bounces", AmmoEffectTable.Restrict(chlorophyteArrow, AmmoEffectFlags.Movement).TileBounces == 3);
Check("movement flag keeps homing after bounce", AmmoEffectTable.Restrict(chlorophyteArrow, AmmoEffectFlags.Movement).HomingAfterBounce);
Check("movement flag removes impact effects", !AmmoEffectTable.Restrict(explosive, AmmoEffectFlags.Movement).Explosion);
Check("impact flag keeps explosion", AmmoEffectTable.Restrict(explosive, AmmoEffectFlags.ImpactEffects).Explosion);
Check("impact flag removes debuffs", AmmoEffectTable.Restrict(ichorArrow, AmmoEffectFlags.ImpactEffects).Debuffs.Count == 0);
AmmoEffectProfile restrictedIchor = AmmoEffectTable.Restrict(ichorArrow, AmmoEffectFlags.None);
Check("restricting does not change the stored profile", ichorArrow.Debuffs.Count == 1 && restrictedIchor.AmmoItemId == ichorArrow.AmmoItemId);
AmmoEffectProfile allFlags = AmmoEffectTable.Restrict(chlorophyteArrow, AmmoEffectFlags.All);
Check("all flags keep a profile unchanged", allFlags == chlorophyteArrow);
Check("piercing flag keeps damage decay", AmmoEffectTable.Restrict(luminiteBullet, AmmoEffectFlags.Piercing).DamageDecayPerHit);
Check("debuff flag removes damage decay", !AmmoEffectTable.Restrict(luminiteBullet, AmmoEffectFlags.Debuffs).DamageDecayPerHit);
Check("movement flag keeps extra updates", AmmoEffectTable.Restrict(highVelocity, AmmoEffectFlags.Movement).ExtraUpdates == 7);
Check("impact flag removes extra updates", AmmoEffectTable.Restrict(highVelocity, AmmoEffectFlags.ImpactEffects).ExtraUpdates == 0);

Check("feature switch clears every ammo group", AmmoEffectTable.FlagsFor(false, true, true, true, true) == AmmoEffectFlags.None);
Check("all ammo groups on gives all flags", AmmoEffectTable.FlagsFor(true, true, true, true, true) == AmmoEffectFlags.All);
Check("ammo groups combine separately",
    AmmoEffectTable.FlagsFor(true, true, false, true, false) == (AmmoEffectFlags.Debuffs | AmmoEffectFlags.Movement));
Check("all ammo groups off gives none", AmmoEffectTable.FlagsFor(true, false, false, false, false) == AmmoEffectFlags.None);

var chlorophyteBounces = new BounceCounter(3, true);
Check("chlorophyte bounce 1 allowed", chlorophyteBounces.TryBounce(out bool halveFirst));
Check("chlorophyte bounce 1 halves damage", halveFirst);
Check("chlorophyte bounce 2 allowed", chlorophyteBounces.TryBounce(out bool halveSecond));
Check("chlorophyte bounce 2 keeps damage", !halveSecond);
Check("chlorophyte bounce 3 allowed", chlorophyteBounces.TryBounce(out bool halveThird));
Check("chlorophyte bounce 3 keeps damage", !halveThird);
CheckBool("chlorophyte bounce 4 rejected", chlorophyteBounces.TryBounce(out _), false);
CheckInt("chlorophyte bounces left after limit", chlorophyteBounces.Remaining, 0);
var meteorBounces = new BounceCounter(1, false);
Check("meteor bounce 1 allowed", meteorBounces.TryBounce(out bool meteorHalve));
Check("meteor bounce 1 keeps damage", !meteorHalve);
CheckBool("meteor bounce 2 rejected", meteorBounces.TryBounce(out _), false);
var noBounces = new BounceCounter(0, true);
CheckBool("zero-bounce counter rejects bounce", noBounces.TryBounce(out _), false);

Vector2 stationary = AmmoEffectTable.PredictTargetPoint(new Vector2(0f, 0f), 10f, new Vector2(100f, 0f), Vector2.Zero);
Check("lead keeps stationary target", stationary == new Vector2(100f, 0f));
Vector2 crossing = AmmoEffectTable.PredictTargetPoint(new Vector2(0f, 0f), 10f, new Vector2(100f, 0f), new Vector2(0f, 5f));
CheckFloat("lead aims ahead of a crossing target x", crossing.X, 100f, 0.01f);
Check("lead aims ahead of a crossing target y", crossing.Y > 50f && crossing.Y < 60f);
Vector2 approaching = AmmoEffectTable.PredictTargetPoint(new Vector2(0f, 0f), 10f, new Vector2(100f, 0f), new Vector2(-5f, 0f));
CheckFloat("lead solves approaching target x", approaching.X, 100f - 5f * (100f / 15f), 0.01f);
Vector2 fleeing = AmmoEffectTable.PredictTargetPoint(new Vector2(0f, 0f), 10f, new Vector2(100f, 0f), new Vector2(20f, 0f));
Check("lead falls back when target outruns shot", fleeing == new Vector2(100f, 0f));
Vector2 zeroSpeed = AmmoEffectTable.PredictTargetPoint(new Vector2(0f, 0f), 0f, new Vector2(100f, 0f), new Vector2(0f, 5f));
Check("lead falls back for zero projectile speed", zeroSpeed == new Vector2(100f, 0f));

Check("profiles cover 23 ammo types", AmmoEffectTable.All.Count == 23);
foreach (AmmoEffectProfile profile in AmmoEffectTable.All)
{
    Check($"profile {profile.AmmoItemId} base projectile is positive", profile.BaseProjectileId > 0);
    Check($"profile {profile.AmmoItemId} crystal shard count is valid", !profile.CrystalShards || profile.CrystalShardCount > 0);
    foreach (DebuffSpec spec in profile.Debuffs)
    {
        Check($"profile {profile.AmmoItemId} debuff roll is valid",
            spec.ChanceDenominator > 0 && spec.ChanceNumerator <= spec.ChanceDenominator && spec.DurationTicks > 0);
    }
}

// Goblin Tinkerer prefix progression.
int Tier(bool preBoss = false, bool hardMode = false, bool mechBoss = false, bool lateBoss = false, int shift = 0) =>
    PrefixProgression.TierForWorld(new ProgressionState(preBoss, hardMode, mechBoss, lateBoss), shift);

var tierTable = PrefixProgression.TierByPrefix;
Check("84 vanilla prefixes mapped", tierTable.Count == 84);
Check("IDs 1 through 84 are all present", Enumerable.Range(1, 84).All(tierTable.ContainsKey));
Check("no prefix sits outside tiers 0 to 3", tierTable.Values.All(t => t >= 0 && t <= PrefixProgression.MaxTier));
Check("every tier has at least one weapon prefix", Enumerable.Range(0, 4).All(t => tierTable.Any(p => p.Value == t && (p.Key <= 61 || p.Key >= 81))));
Check("every tier has at least one accessory prefix", Enumerable.Range(0, 4).All(t => tierTable.Any(p => p.Value == t && p.Key >= 62 && p.Key <= 80)));
Check("weapon count is 65", tierTable.Count(p => p.Key <= 61 || p.Key >= 81) == 65);
Check("accessory count is 19", tierTable.Count(p => p.Key >= 62 && p.Key <= 80) == 19);
CheckInt("tier 0 has 45 prefixes", PrefixProgression.UnlockedPrefixCount(0), 45);
CheckInt("tier 1 has 64 prefixes", PrefixProgression.UnlockedPrefixCount(1), 64);
CheckInt("tier 2 has 74 prefixes", PrefixProgression.UnlockedPrefixCount(2), 74);
CheckInt("tier 3 has all 84 prefixes", PrefixProgression.UnlockedPrefixCount(3), 84);

Check("Keen is early game", PrefixProgression.TierForPrefix(36) == 0);
Check("Quick is early game", PrefixProgression.TierForPrefix(42) == 0);
Check("Light is early game", PrefixProgression.TierForPrefix(15) == 0);
Check("Jagged is early game", PrefixProgression.TierForPrefix(69) == 0);
Check("Savage opens at pre-hardmode", PrefixProgression.TierForPrefix(4) == 1);
Check("Sighted opens at pre-hardmode", PrefixProgression.TierForPrefix(16) == 1);
Check("Rapid opens at pre-hardmode", PrefixProgression.TierForPrefix(17) == 1);
Check("Murderous opens at pre-hardmode", PrefixProgression.TierForPrefix(46) == 1);
Check("Superior opens at hardmode", PrefixProgression.TierForPrefix(37) == 2);
Check("Deadly opens at hardmode", PrefixProgression.TierForPrefix(20) == 2);
Check("Ruthless opens at hardmode", PrefixProgression.TierForPrefix(57) == 2);
Check("Celestial opens at hardmode", PrefixProgression.TierForPrefix(34) == 2);
Check("Lucky opens at hardmode", PrefixProgression.TierForPrefix(68) == 2);
Check("Godly opens at mechanical bosses", PrefixProgression.TierForPrefix(59) == 3);
Check("Demonic opens at mechanical bosses", PrefixProgression.TierForPrefix(60) == 3);
Check("Legendary opens at mechanical bosses", PrefixProgression.TierForPrefix(81) == 3);
Check("Unreal opens at mechanical bosses", PrefixProgression.TierForPrefix(82) == 3);
Check("Mythical opens at mechanical bosses", PrefixProgression.TierForPrefix(83) == 3);
Check("Legendary2 opens at mechanical bosses", PrefixProgression.TierForPrefix(84) == 3);
Check("Warding accessory opens at mechanical bosses", PrefixProgression.TierForPrefix(65) == 3);
Check("Menacing opens at mechanical bosses", PrefixProgression.TierForPrefix(72) == 3);
Check("Quick accessory opens at mechanical bosses", PrefixProgression.TierForPrefix(76) == 3);
Check("Violent opens at mechanical bosses", PrefixProgression.TierForPrefix(80) == 3);

Check("fresh world is tier 0", Tier() == 0);
Check("any pre-hardmode boss opens tier 1", Tier(preBoss: true) == 1);
Check("hardmode opens tier 2", Tier(hardMode: true) == 2);
Check("hardmode after a boss is still tier 2", Tier(preBoss: true, hardMode: true) == 2);
Check("mechanical boss opens tier 3", Tier(mechBoss: true) == 3);
Check("mechanical boss in hardmode is tier 3", Tier(hardMode: true, mechBoss: true) == 3);
Check("late boss opens tier 3", Tier(lateBoss: true) == 3);
Check("late boss beats lower flags", Tier(preBoss: true, hardMode: true, lateBoss: true) == 3);
Check("base tier ignores shift", PrefixProgression.BaseTierForWorld(new ProgressionState(true, false, false, false)) == 1);
Check("shift range is -3 to 3", PrefixProgression.MinTierShift == -3 && PrefixProgression.MaxTierShift == 3);
Check("clamp low", PrefixProgression.ClampTier(-4) == 0 && PrefixProgression.ClampTier(-1) == 0);
Check("clamp high", PrefixProgression.ClampTier(4) == 3 && PrefixProgression.ClampTier(9) == 3);
Check("clamp keeps tier", PrefixProgression.ClampTier(2) == 2);
Check("positive shift opens sooner", Tier(shift: 1) == 1 && Tier(shift: 3) == 3);
Check("negative shift holds back", Tier(preBoss: true, shift: -1) == 0);
Check("negative shift on hardmode", Tier(hardMode: true, shift: -1) == 1);
Check("shift is capped at tier 3", Tier(lateBoss: true, shift: 3) == 3);
Check("shift is floored at tier 0", Tier(shift: -3) == 0);
Check("tier keys", PrefixProgression.TierKey(0) == "EarlyGame" &&
    PrefixProgression.TierKey(1) == "PreHardmode" &&
    PrefixProgression.TierKey(2) == "Hardmode" &&
    PrefixProgression.TierKey(3) == "MechanicalBosses");
Check("unknown tier key is empty", PrefixProgression.TierKey(-1) == "" && PrefixProgression.TierKey(4) == "");
Check("tier 0 requirement is any boss", PrefixProgression.NextRequirementKey(0) == "AnyBoss");
Check("tier 1 requirement is Wall of Flesh", PrefixProgression.NextRequirementKey(1) == "WallOfFlesh");
Check("tier 2 requirement is Mechanical Boss", PrefixProgression.NextRequirementKey(2) == "MechanicalBoss");
Check("tier 3 has no next requirement", PrefixProgression.NextRequirementKey(3) == "");
Check("invalid tier has no next requirement", PrefixProgression.NextRequirementKey(-1) == "" && PrefixProgression.NextRequirementKey(4) == "");
Check("unshifted next requirement at tier 0", PrefixProgression.NextRequirementKeyForWorld(0, 0) == "AnyBoss");
Check("unshifted next requirement at tier 1", PrefixProgression.NextRequirementKeyForWorld(1, 0) == "WallOfFlesh");
Check("unshifted next requirement at tier 2", PrefixProgression.NextRequirementKeyForWorld(2, 0) == "MechanicalBoss");
Check("unshifted next requirement at max", PrefixProgression.NextRequirementKeyForWorld(3, 0) == "");
Check("shifted up next requirement skips unchanged tiers", PrefixProgression.NextRequirementKeyForWorld(0, 1) == "AnyBoss");
Check("shifted up at tier 1 still needs Wall of Flesh", PrefixProgression.NextRequirementKeyForWorld(1, 1) == "WallOfFlesh");
Check("shifted up to max has no next requirement", PrefixProgression.NextRequirementKeyForWorld(0, 3) == "" &&
    PrefixProgression.NextRequirementKeyForWorld(2, 1) == "");
Check("shifted down skips bosses that do not raise the tier", PrefixProgression.NextRequirementKeyForWorld(0, -1) == "WallOfFlesh" &&
    PrefixProgression.NextRequirementKeyForWorld(1, -1) == "WallOfFlesh");
Check("shifted down at tier 2 needs a mechanical boss", PrefixProgression.NextRequirementKeyForWorld(2, -1) == "MechanicalBoss");
Check("shifted down at max has no next requirement", PrefixProgression.NextRequirementKeyForWorld(3, -1) == "");
Check("shift holding tier 0 has no next requirement", PrefixProgression.NextRequirementKeyForWorld(0, -3) == "");
Check("Godly locked at tier 0", !PrefixProgression.IsAllowed(59, 0));
Check("Godly locked at tier 1", !PrefixProgression.IsAllowed(59, 1));
Check("Godly locked at tier 2", !PrefixProgression.IsAllowed(59, 2));
Check("Godly allowed at tier 3", PrefixProgression.IsAllowed(59, 3));
Check("Superior locked at tier 1", !PrefixProgression.IsAllowed(37, 1));
Check("Superior allowed at tier 2", PrefixProgression.IsAllowed(37, 2));
Check("Keen allowed at every tier", Enumerable.Range(0, 4).All(t => PrefixProgression.IsAllowed(36, t)));
Check("modded prefix 9000 stays allowed at tier 0", PrefixProgression.IsAllowed(9000, 0));
Check("modded prefix 9000 stays allowed at tier 3", PrefixProgression.IsAllowed(9000, 3));
Check("modded prefix 9000 blocked when modded prefixes are off", !PrefixProgression.IsAllowed(9000, 0, false));
Check("vanilla prefix keeps its tier when modded prefixes are off", !PrefixProgression.IsAllowed(59, 0, false) &&
    PrefixProgression.IsAllowed(1, 0, false));
Check("unknown tier for modded prefix", PrefixProgression.TierForPrefix(9000) == -1);

var order = new[] { 1, 4, 16, 20, 36, 59, 81, 9000 };
var allowedEarly = PrefixProgression.AllowedPrefixes(order, 0);
Check("filter keeps input order", string.Join(',', allowedEarly) == "1,36,9000");
var allowedEarlyWithoutModded = PrefixProgression.AllowedPrefixes(order, 0, false);
Check("filter can drop modded prefixes", string.Join(',', allowedEarlyWithoutModded) == "1,36");
var allowedHardmode = PrefixProgression.AllowedPrefixes(order, 2);
Check("hardmode filter opens tier 2", string.Join(',', allowedHardmode) == "1,4,16,20,36,9000");
var allowedMax = PrefixProgression.AllowedPrefixes(order, 3);
Check("max tier keeps every prefix", allowedMax.Count == order.Length);
Check("filter of empty list is empty", PrefixProgression.AllowedPrefixes(Array.Empty<int>(), 0).Count == 0);

var tracker = new TierAnnouncementTracker();
Check("new tracker starts empty", tracker.LastAnnouncedTier == -1);
Check("first opening announces", tracker.Observe(0) && tracker.LastAnnouncedTier == 0);
Check("reopening the same tier stays quiet", !tracker.Observe(0) && tracker.LastAnnouncedTier == 0);
Check("a new tier announces once", tracker.Observe(1) && !tracker.Observe(1) && tracker.LastAnnouncedTier == 1);
Check("going back to an earlier tier announces the change", tracker.Observe(0) && tracker.LastAnnouncedTier == 0);
Check("invalid tiers are ignored", !tracker.Observe(-1) && !tracker.Observe(4) && tracker.LastAnnouncedTier == 0);
tracker.Reset();
Check("reset announces the current tier again", tracker.LastAnnouncedTier == -1 && tracker.Observe(2));

var weights = new[] { 1.0, 3.0 };
Check("roll at start picks first", PrefixProgression.PickIndex(weights, 0.0) == 0);
Check("roll just below 0.25 picks first", PrefixProgression.PickIndex(weights, 0.2499) == 0);
Check("roll at 0.25 picks second", PrefixProgression.PickIndex(weights, 0.25) == 1);
Check("roll near 1 picks last positive", PrefixProgression.PickIndex(weights, 0.9999) == 1);
Check("skips zero weights", PrefixProgression.PickIndex(new[] { 0.0, 2.0, 0.0 }, 0.0) == 1);
Check("skips negative weights", PrefixProgression.PickIndex(new[] { -1.0, 1.0, 2.0 }, 0.5) == 2);
Check("no weights returns -1", PrefixProgression.PickIndex(Array.Empty<double>(), 0.5) == -1);
Check("all zero weights returns -1", PrefixProgression.PickIndex(new[] { 0.0, 0.0 }, 0.5) == -1);
Check("negative roll returns -1", PrefixProgression.PickIndex(weights, -0.1) == -1);
Check("roll of 1 returns -1", PrefixProgression.PickIndex(weights, 1.0) == -1);

// Lucky Horseshoe accessories.
const int Hermes = 54;
const int Balloon = 159;
const int Shortsword = 350;
const int Modded = 6000;

var registry = new HorseshoeRegistry();
Check("unlisted item grants nothing", registry.EffectFor(Hermes) == HorseshoeEffect.None);
registry.SetConfigured([Hermes, 0, -1], fallImmunity: true);
Check("config grants luck and fall immunity", registry.EffectFor(Hermes) == new HorseshoeEffect(true, true));
Check("empty config entries are skipped", registry.EffectFor(0) == HorseshoeEffect.None && registry.EffectFor(-1) == HorseshoeEffect.None);
registry.SetConfigured([Hermes], fallImmunity: false);
Check("config can grant luck only", registry.EffectFor(Hermes) == new HorseshoeEffect(true, false));
registry.SetConfigured([], fallImmunity: true);
Check("config replace removes old entries", registry.EffectFor(Hermes) == HorseshoeEffect.None);

registry.Enabled = false;
registry.SetConfigured([Hermes], fallImmunity: true);
Check("turning the feature off removes every effect", registry.EffectFor(Hermes) == HorseshoeEffect.None);
registry.Enabled = true;
Check("turning the feature back on restores the effect", registry.EffectFor(Hermes) == new HorseshoeEffect(true, true));

registry.Register(Modded, fallImmunity: false);
registry.SetConfigured([Modded], fallImmunity: true);
Check("either source grants fall immunity", registry.EffectFor(Modded) == new HorseshoeEffect(true, true));
registry.SetConfigured([], fallImmunity: true);
Check("registration survives config change", registry.EffectFor(Modded) == new HorseshoeEffect(true, false));
Check("unregister reports removal", registry.Unregister(Modded) && !registry.Unregister(Modded));
Throws<ArgumentOutOfRangeException>("register rejects type 0", () => registry.Register(0, true));

var blanket = new HorseshoeRegistry();
Check("all-accessories is off by default", blanket.EffectFor(Balloon) == HorseshoeEffect.None);
blanket.SetConfigured([], fallImmunity: true, allAccessories: true);
Check("all-accessories grants an accessory", blanket.EffectFor(Balloon, isAccessory: true) == new HorseshoeEffect(true, true));
Check("all-accessories skips non-accessories", blanket.EffectFor(Shortsword, isAccessory: false) == HorseshoeEffect.None);
Check("all-accessories still rejects empty item types", blanket.EffectFor(0, isAccessory: true) == HorseshoeEffect.None);
blanket.SetConfigured([], fallImmunity: false, allAccessories: true);
Check("all-accessories can grant luck only", blanket.EffectFor(Balloon, isAccessory: true) == new HorseshoeEffect(true, false));
blanket.SetConfigured([], fallImmunity: true, allAccessories: true, excludedItemTypes: [Balloon, 0, -1]);
Check("exclusion list leaves an accessory out",
    blanket.EffectFor(Balloon, isAccessory: true) == HorseshoeEffect.None
    && blanket.EffectFor(Hermes, isAccessory: true) == new HorseshoeEffect(true, true));
blanket.SetConfigured([Balloon], fallImmunity: true, allAccessories: true, excludedItemTypes: [Balloon]);
Check("explicit config wins over the exclusion list", blanket.EffectFor(Balloon, isAccessory: true) == new HorseshoeEffect(true, true));
blanket.Register(Balloon, fallImmunity: false);
blanket.SetConfigured([], fallImmunity: true, allAccessories: true, excludedItemTypes: [Balloon]);
Check("Mod.Call registration wins over the exclusion list",
    blanket.EffectFor(Balloon, isAccessory: true) == new HorseshoeEffect(true, false));

var nulls = new HorseshoeRegistry();
nulls.SetConfigured(null, fallImmunity: true, allAccessories: false, excludedItemTypes: null);
Check("null config lists are treated as empty", nulls.EffectFor(Balloon) == HorseshoeEffect.None);
blanket.SetConfigured([], fallImmunity: true, allAccessories: true);
blanket.Clear();
Check("Clear turns off all-accessories and exclusions", blanket.EffectFor(Balloon, isAccessory: true) == HorseshoeEffect.None);

var calls = new HorseshoeRegistry();
Check("AddAccessory defaults to fall immunity", HorseshoeCalls.Handle(calls, ["AddAccessory", Modded]) is true
    && calls.EffectFor(Modded) == new HorseshoeEffect(true, true));
HorseshoeCalls.Handle(calls, ["addaccessory", Hermes, false]);
Check("command names ignore case and take fallImmunity", calls.EffectFor(Hermes) == new HorseshoeEffect(true, false));
Check("GrantsLuck", HorseshoeCalls.Handle(calls, ["GrantsLuck", Hermes]) is true);
Check("GrantsFallImmunity", HorseshoeCalls.Handle(calls, ["GrantsFallImmunity", Hermes]) is false
    && HorseshoeCalls.Handle(calls, ["GrantsFallImmunity", Modded]) is true);
Check("short item types work", HorseshoeCalls.Handle(calls, ["GrantsLuck", (short)Hermes]) is true);
Check("RemoveAccessory", HorseshoeCalls.Handle(calls, ["RemoveAccessory", Hermes]) is true
    && HorseshoeCalls.Handle(calls, ["GrantsLuck", Hermes]) is false
    && HorseshoeCalls.Handle(calls, ["RemoveAccessory", Hermes]) is false);
calls.SetConfigured([], fallImmunity: true, allAccessories: true, excludedItemTypes: [Balloon]);
Check("GrantsLuck sees the all-accessories option", HorseshoeCalls.Handle(calls, ["GrantsLuck", Hermes]) is true);
Check("GrantsLuck respects the exclusion list", HorseshoeCalls.Handle(calls, ["GrantsLuck", Balloon]) is false);
Check("GrantsFallImmunity sees the all-accessories option", HorseshoeCalls.Handle(calls, ["GrantsFallImmunity", Hermes]) is true);
Throws<ArgumentException>("no arguments", () => HorseshoeCalls.Handle(calls, []));
Throws<ArgumentException>("null arguments", () => HorseshoeCalls.Handle(calls, null));
Throws<ArgumentException>("non-string command", () => HorseshoeCalls.Handle(calls, [5]));
Throws<ArgumentException>("unknown command", () => HorseshoeCalls.Handle(calls, ["Explode", 1]));
Throws<ArgumentException>("missing item type", () => HorseshoeCalls.Handle(calls, ["AddAccessory"]));
Throws<ArgumentException>("too many arguments", () => HorseshoeCalls.Handle(calls, ["GrantsLuck", 1, true]));
Throws<ArgumentException>("string item type", () => HorseshoeCalls.Handle(calls, ["AddAccessory", "54"]));
Throws<ArgumentException>("non-bool fall immunity", () => HorseshoeCalls.Handle(calls, ["AddAccessory", 54, 1]));
Throws<ArgumentException>("invalid item type", () => HorseshoeCalls.Handle(calls, ["AddAccessory", 0]));
calls.Clear();
Check("Clear empties the registry", calls.EffectFor(Modded) == HorseshoeEffect.None);
Check("no tooltip without the effect", HorseshoeText.TooltipKey(HorseshoeEffect.None, showTooltip: true) is null);
Check("tooltip names luck only", HorseshoeText.TooltipKey(new HorseshoeEffect(true, false), showTooltip: true) == HorseshoeText.LuckKey);
Check("tooltip names luck and fall immunity",
    HorseshoeText.TooltipKey(new HorseshoeEffect(true, true), showTooltip: true) == HorseshoeText.LuckAndFallImmunityKey);
Check("tooltip can be switched off", HorseshoeText.TooltipKey(new HorseshoeEffect(true, true), showTooltip: false) is null);

// Greater Stink Potion.
const int Min = StinkDuration.TicksPerMinute;
int cap = StinkDuration.MinutesToTicks(30);
CheckInt("stacking adds durations", StinkDuration.Stack(5 * Min, 10 * Min, cap), 15 * Min);
CheckInt("two Greater Stink Potions stack to 20 minutes", StinkDuration.Stack(10 * Min, 10 * Min, 30 * Min), 20 * Min);
CheckInt("stacking stops at cap", StinkDuration.Stack(25 * Min, 10 * Min, cap), 30 * Min);
CheckInt("cap never shortens current", StinkDuration.Stack(40 * Min, 10 * Min, cap), 40 * Min);
CheckInt("cap below one drink keeps the drink", StinkDuration.Stack(0, 10 * Min, 5 * Min), 10 * Min);
CheckInt("single long drink is not cut short by the cap", StinkDuration.Stack(0, 60 * Min, 30 * Min), 60 * Min);
CheckInt("negative inputs clamp to zero", StinkDuration.Stack(-5, -5, cap), 0);
CheckInt("no overflow near int max", StinkDuration.Stack(int.MaxValue, int.MaxValue, int.MaxValue), int.MaxValue);
CheckInt("minutes clamp low", StinkDuration.MinutesToTicks(1), StinkDuration.MinCapMinutes * Min);
CheckInt("minutes clamp high", StinkDuration.MinutesToTicks(999), StinkDuration.MaxCapMinutes * Min);
CheckInt("Greater Stink Potion default is 10 minutes", StinkDuration.GreaterPotionTicksFor(StinkDuration.DefaultGreaterMinutes), 10 * Min);
CheckInt("Greater Stink Potion duration clamps low", StinkDuration.GreaterPotionTicksFor(1), StinkDuration.MinGreaterMinutes * Min);
CheckInt("Greater Stink Potion duration clamps high", StinkDuration.GreaterPotionTicksFor(999), StinkDuration.MaxGreaterMinutes * Min);
CheckInt("Greater Stink Potion default constant matches 10 minutes", StinkDuration.GreaterPotionTicks, 10 * Min);
CheckText("format zero", StinkDuration.FormatDuration(0), "0 seconds");
CheckText("format negative", StinkDuration.FormatDuration(-50), "0 seconds");
CheckText("format one second singular", StinkDuration.FormatDuration(1), "1 second");
CheckText("format partial second rounds up", StinkDuration.FormatDuration(61), "2 seconds");
CheckText("format whole minute singular", StinkDuration.FormatDuration(Min), "1 minute");
CheckText("format several minutes", StinkDuration.FormatDuration(10 * Min), "10 minutes");
CheckText("format minutes and seconds", StinkDuration.FormatDuration(90 * 60), "1 minute 30 seconds");
CheckText("format many minutes and one second", StinkDuration.FormatDuration(2 * Min + 60), "2 minutes 1 second");
Check("format int max does not overflow", StinkDuration.FormatDuration(int.MaxValue).Contains("minutes"));
Check("Gold Chest style is stocked on a zero roll", StinkLoot.ShouldStock(StinkLoot.GoldChestStyle, 0));
Check("Gold Chest style is skipped on other rolls", !StinkLoot.ShouldStock(StinkLoot.GoldChestStyle, 1));
Check("other chest styles are never stocked", !StinkLoot.ShouldStock(0, 0));
Check("loot chance has more than one outcome", StinkLoot.ChanceDenominator > 1);
CheckInt("loot stocks one potion at a time", StinkLoot.PotionStack, 1);

// Galebound armor.
const int Helmet = 100;
const int Breastplate = 101;
const int Leggings = 102;
CheckInt("total defense is end-game", RangerArmorStats.TotalDefense(), 60);
Check("each piece has positive defense",
    RangerArmorStats.HelmetDefense > 0 && RangerArmorStats.BreastplateDefense > 0 && RangerArmorStats.LeggingsDefense > 0);
Check("defense totals the three pieces",
    RangerArmorStats.TotalDefense() ==
    RangerArmorStats.HelmetDefense + RangerArmorStats.BreastplateDefense + RangerArmorStats.LeggingsDefense);
CheckClose("ranged damage without set bonus", RangerArmorStats.RangedDamageBonus(false), 0.30f);
CheckClose("ranged damage with set bonus", RangerArmorStats.RangedDamageBonus(true), 0.42f);
CheckClose("ranged crit without set bonus", RangerArmorStats.RangedCritBonus(false), 13f);
CheckClose("ranged crit with set bonus", RangerArmorStats.RangedCritBonus(true), 18f);
CheckClose("ammo conservation is 20 percent", RangerArmorStats.BreastplateAmmoConservation, 0.20f);
CheckClose("movement speed bonus is 10 percent", RangerArmorStats.LeggingsMoveSpeed, 0.10f);
Check("full set matches", RangerArmorStats.IsFullSet(Helmet, Breastplate, Leggings, Helmet, Breastplate, Leggings));
Check("wrong helmet breaks set", !RangerArmorStats.IsFullSet(999, Breastplate, Leggings, Helmet, Breastplate, Leggings));
Check("wrong breastplate breaks set", !RangerArmorStats.IsFullSet(Helmet, 999, Leggings, Helmet, Breastplate, Leggings));
Check("wrong leggings breaks set", !RangerArmorStats.IsFullSet(Helmet, Breastplate, 999, Helmet, Breastplate, Leggings));
Check("none equipped is not a set", !RangerArmorStats.IsFullSet(-1, -1, -1, Helmet, Breastplate, Leggings));
Check("unresolved item type never matches", !RangerArmorStats.IsFullSet(-1, -1, -1, -1, -1, -1));
Check("zero item type never matches", !RangerArmorStats.IsFullSet(0, 0, 0, 0, 0, 0));
Check("helmet recipe is end-game",
    RangerArmorStats.HelmetLuminiteBars > 0 && RangerArmorStats.HelmetVortexFragments > 0);
Check("breastplate recipe is end-game",
    RangerArmorStats.BreastplateLuminiteBars > 0 && RangerArmorStats.BreastplateVortexFragments > 0);
Check("leggings recipe is end-game",
    RangerArmorStats.LeggingsLuminiteBars > 0 && RangerArmorStats.LeggingsVortexFragments > 0);
Check("each recipe needs both lunar materials",
    RangerArmorStats.HelmetLuminiteBars > 0 && RangerArmorStats.HelmetVortexFragments > 0 &&
    RangerArmorStats.BreastplateLuminiteBars > 0 && RangerArmorStats.BreastplateVortexFragments > 0 &&
    RangerArmorStats.LeggingsLuminiteBars > 0 && RangerArmorStats.LeggingsVortexFragments > 0);

Console.WriteLine($"{passed} passed, {failures} failed");
return failures == 0 ? 0 : 1;
