using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace Stockpile_It_.Patches
{
    [HarmonyPatch(typeof(Selector), "HandleMapClicks")]
    public static class SelectorHandleMapClicksPatch
    {
        [HarmonyPrefix]
        public static bool Prefix()
        {
            Event current = Event.current;
            if (current.type != EventType.MouseDown || current.button != 1 || Find.Selector.AnyPawnSelected)
            {
                return true;
            }

            List<Thing> clickedItems = GenUI.ThingsUnderMouse(UI.MouseMapPosition(), 0.8f, TargetingParameters.ForThing())
                .Where(thing => thing.def.category == ThingCategory.Item)
                .ToList();

            if (clickedItems.Count == 0)
            {
                return true;
            }

            Map map = Find.CurrentMap;
            List<FloatMenuOption> options = clickedItems
                .Select(thing => StorageMenuUtility.CreateAddToStorageOption(thing, map))
                .ToList();
            Find.WindowStack.Add(new FloatMenu(options));
            current.Use();
            return false;
        }
    }
}
