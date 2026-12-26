using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Stockpile_It_.Patches
{
    [HarmonyPatch(typeof(FloatMenuMakerMap), nameof(FloatMenuMakerMap.GetOptions))]
    public static class FloatMenuMakerMapPatch
    {
        // Vanilla reaches this call only after it validates the click and selected pawns.
        [HarmonyPostfix]
        [HarmonyInfix(typeof(FloatMenuMakerMap), "GetProviderOptions", typeof(FloatMenuContext), typeof(List<FloatMenuOption>))]
        public static void AddStorageOptions(FloatMenuContext context, List<FloatMenuOption> options)
        {
            foreach (Thing thing in context.ClickedThings)
            {
                if (thing.def.category == ThingCategory.Item)
                {
                    options.Add(StorageMenuUtility.CreateAddToStorageOption(thing, context.map));
                }
            }
        }
    }
}
