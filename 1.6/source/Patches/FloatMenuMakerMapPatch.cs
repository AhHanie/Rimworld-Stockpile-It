using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Stockpile_It_.Patches
{
    [HarmonyPatch(typeof(FloatMenuMakerMap), nameof(FloatMenuMakerMap.GetOptions))]
    public static class FloatMenuMakerMapPatch
    {
        [HarmonyPostfix]
        public static void Postfix(ref FloatMenuContext context, List<FloatMenuOption> __result)
        {
            if (context == null)
            {
                return;
            }

            foreach (Thing thing in context.ClickedThings)
            {
                if (thing.def.category == ThingCategory.Item)
                {
                    __result.Add(StorageMenuUtility.CreateAddToStorageOption(thing, context.map));
                }
            }
        }
    }
}
