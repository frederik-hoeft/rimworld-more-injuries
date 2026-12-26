using HarmonyLib;
using MoreInjuries.HealthConditions;
using Verse;

namespace MoreInjuries.Patches;

[HarmonyPatch(typeof(Thing), nameof(Thing.TakeDamage))]
public static class Patch_Thing_TakeDamage
{
    internal static void Prefix(Thing __instance, out MoreInjuryComp.DamageCallbackState? __state) =>
        __state = __instance is Pawn pawn && pawn.TryGetComp(out MoreInjuryComp comp) ? comp.BeginDamage() : null;

    internal static void Postfix(Thing __instance, DamageWorker.DamageResult __result, MoreInjuryComp.DamageCallbackState? __state)
    {
        if (__state is not { } outer || __instance is not Pawn compHolder || !compHolder.TryGetComp(out MoreInjuryComp comp))
        {
            return;
        }
        // only apply to non-null map to prevent conflicts with pawn generation
        if (compHolder.Map is not null && comp.CallbackActive)
        {
            comp.PostDamageFull(__result);
        }
        comp.EndDamage(outer);
    }
}
