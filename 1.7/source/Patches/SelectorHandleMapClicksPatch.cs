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
        public static bool Prefix(Selector __instance)
        {
            Event current = Event.current;
            if (current.type != EventType.mouseDown || current.button != 1 || __instance.AnyPawnSelected)
            {
                return true;
            }

            List<object> selectedObjects = __instance.SelectedObjectsListForReading;
            if (selectedObjects.Count >= 2 && selectedObjects.All(obj => obj is Thing thing && thing.def.category == ThingCategory.Item))
            {
                List<Thing> selectedItems = selectedObjects.Cast<Thing>().ToList();
                FloatMenuOption batchOption = StorageMenuUtility.CreateAddSelectedItemsToStorageOption(selectedItems, Find.CurrentMap);
                Find.WindowStack.Add(new FloatMenu(new List<FloatMenuOption> { batchOption }));
                current.Use();
                return false;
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
