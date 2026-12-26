using HarmonyLib;
using Verse;

namespace Stockpile_It_
{
    public class Mod : Verse.Mod
    {
        public Mod(ModContentPack content) : base(content)
        {
            LongEventHandler.QueueLongEvent(Init, "StockpileIt.LoadingLabel", doAsynchronously: true, null);
        }

        private void Init()
        {
            new Harmony("sk.stockpileit").PatchAll(typeof(Mod).Assembly);
        }
    }
}
