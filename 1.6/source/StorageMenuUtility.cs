using System.Collections.Generic;
using System.Linq;
using FloatSubMenus;
using RimWorld;
using Verse;

namespace Stockpile_It_
{
    public static class StorageMenuUtility
    {
        public static FloatMenuOption CreateAddToStorageOption(Thing thing, Map map)
        {
            ThingDef itemDef = thing.GetInnerIfMinified().def;
            List<FloatMenuOption> subOptions = new List<FloatMenuOption>();
            HashSet<StorageSettings> seen = new HashSet<StorageSettings>();

            foreach (IHaulDestination destination in map.haulDestinationManager.AllHaulDestinationsListForReading)
            {
                StorageSettings parentSettings = destination.GetParentStoreSettings();
                if (parentSettings != null && !parentSettings.AllowedToAccept(itemDef))
                {
                    continue;
                }

                StorageSettings settings = destination.GetStoreSettings();
                if (!seen.Add(settings))
                {
                    continue;
                }

                subOptions.Add(new FloatMenuOption(LabelFor(destination), () => settings.filter.SetAllow(itemDef, true)));
            }

            if (subOptions.Count == 0)
            {
                subOptions.Add(new FloatMenuOption("StockpileIt.NoEligibleStorage".Translate(), null));
            }

            return FloatSubMenu.CompatMMMCreate("StockpileIt.AddToStorage".Translate(), subOptions, thing.def);
        }

        public static FloatMenuOption CreateAddSelectedItemsToStorageOption(IEnumerable<Thing> selectedItems, Map map)
        {
            List<Thing> items = selectedItems.ToList();
            HashSet<ThingDef> itemDefs = new HashSet<ThingDef>(items.Select(thing => thing.GetInnerIfMinified().def));

            List<FloatMenuOption> subOptions = new List<FloatMenuOption>();
            HashSet<StorageSettings> seen = new HashSet<StorageSettings>();

            foreach (IHaulDestination destination in map.haulDestinationManager.AllHaulDestinationsListForReading)
            {
                StorageSettings settings = destination.GetStoreSettings();
                if (!seen.Add(settings))
                {
                    continue;
                }

                StorageSettings parentSettings = destination.GetParentStoreSettings();
                List<ThingDef> pendingDefs = itemDefs
                    .Where(def => (parentSettings == null || parentSettings.AllowedToAccept(def)) && !settings.filter.Allows(def))
                    .ToList();

                if (pendingDefs.Count == 0)
                {
                    continue;
                }

                subOptions.Add(new FloatMenuOption(LabelFor(destination), () =>
                {
                    foreach (ThingDef def in pendingDefs)
                    {
                        if ((parentSettings == null || parentSettings.AllowedToAccept(def)) && !settings.filter.Allows(def))
                        {
                            settings.filter.SetAllow(def, true);
                        }
                    }
                }));
            }

            if (subOptions.Count == 0)
            {
                subOptions.Add(new FloatMenuOption("StockpileIt.NoEligibleStorage".Translate(), null));
            }

            return FloatSubMenu.CompatMMMCreate("StockpileIt.AddSelectedItemsToStorage".Translate(), subOptions, items[0].def);
        }

        private static string LabelFor(IHaulDestination destination)
        {
            if (destination is IStorageGroupMember member && member.Group != null)
            {
                return member.Group.RenamableLabel;
            }

            if (destination is ISlotGroupParent slotGroupParent)
            {
                return slotGroupParent.SlotYielderLabel();
            }

            return ((Thing)destination).LabelCap;
        }
    }
}
