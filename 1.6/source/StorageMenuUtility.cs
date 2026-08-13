using System.Collections.Generic;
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
