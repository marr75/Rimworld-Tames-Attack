using HarmonyLib;
using Verse;

namespace aRandomKiwi.KFM
{
    /*
     * Interception despawing signal from a MAP to erase the references in the GCKFM (PMID)
     */
    internal class MapDeiniter_Patch
    {
        [HarmonyPatch(typeof(MapDeiniter), "NotifyEverythingWhichUsesMapReference")]
        public class NotifyEverythingWhichUsesMapReference
        {
            [HarmonyPostfix]
            public static void Listener(Map map)
            {
                //Log.Message("MAP DESPAWN !!!");
                Utils.GCKFM.purgeMapReference(map.GetUniqueLoadID());
            }
        }
    }
}