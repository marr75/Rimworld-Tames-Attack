using System.Collections.Generic;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace aRandomKiwi.KFM; 

public class Alert_NoRallyZone : Alert
{
    public Alert_NoRallyZone()
    {
        defaultLabel = "KFM_AlertNoRallyZoneTitle".Translate();
        defaultExplanation = "KFM_AlertNoRallyZoneDesc".Translate();
        defaultPriority = AlertPriority.Critical;
    }

    protected override Color BGColor
    {
        get
        {
            var num = Pulser.PulseBrightness(0.5f, Pulser.PulseBrightness(0.5f, 0.6f));
            return new Color(num, num, num) * color;
        }
    }

    public override AlertReport GetReport()
    {
        var ok = true;
        List<GlobalTargetInfo> obj = null;

        if (Settings.hideRallyPointWarning)
            return false;

        foreach(var map in Find.Maps) {
            var pos = Utils.GCKFM.getRallyPoint(map.GetUniqueLoadID());
            if ( pos.x < 0)
            {
                if(obj == null)
                    obj = new List<GlobalTargetInfo>();

                //Add World Item
                obj.Add(new GlobalTargetInfo( map.Center , map));

                ok = false;
            }
        }
        return !ok ? AlertReport.CulpritsAre( obj ) : false;
    }

    Color color = new Color(0.95294f, 0.611764f, 0.070588f,1.0f);
}