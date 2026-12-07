using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace aRandomKiwi.KFM
{
    public class Designator_TargetToKill : Designator
    {
        public Designator_TargetToKill(string PID)
        {
            this.PID = PID;
            defaultLabel = "KFM_ForceKillPackContextLabel".Translate();
            defaultDesc = "KFM_ForceKillPackContextLabel".Translate();
            soundDragSustain = SoundDefOf.Designate_DragAreaDelete;
            soundDragChanged = null;
            soundSucceeded = SoundDefOf.Designate_ZoneDelete;
            useMouseIcon = true;
            icon = Utils.texForceKill;
            hotKey = KeyBindingDefOf.Misc4;
        }

        public override AcceptanceReport CanDesignateCell(IntVec3 c)
        {
            if (!c.InBounds(Map))
            {
                return false;
            }
            if (!KillablesInCell(c).Any())
            {
                return "KFM_DesignatorKillNeedSelectKillable".Translate();
            }
            return true;
        }

        public override AcceptanceReport CanDesignateThing(Thing t)
        {
            base.CanDesignateThing(t);

            //Check if this is a valid enemy
            if ( !Utils.isValidEnemy(t) )
                return false;

            //Check if all pack members can access the target
            if (!Utils.GCKFM.canPackMembersReach(t.Map, PID, t.Position))
                return false;

            target = t;

            return true;
        }

        public override int DraggableDimensions
        {
            get
            {
                return 0;
            }
        }

        public override bool DragDrawMeasurements
        {
            get
            {
                return false;
            }
        }

        public override void DesignateMultiCell(IEnumerable<IntVec3> cells)
        {
            throw new NotImplementedException();
        }

        public override void DesignateSingleCell(IntVec3 c)
        {
            pos = c;
            cmap = Current.Game.CurrentMap;
        }

        protected override void FinalizeDesignationSucceeded()
        {
            base.FinalizeDesignationSucceeded();

            //We check if at least 50% of the members of the pack are close to each other
            if (Utils.GCKFM.isHalfOfPackNearEachOther(target.Map, PID))
            {
                var PMID = Utils.GCKFM.getPackMapID(target.Map, PID);
                //If necessary, we force non-return to the rallying point of the members to save time
                Utils.GCKFM.setLastAffectedEndedGT(PMID,Find.TickManager.TicksGame);
            }

            //We force the call to checkEnnemies at the next Tick to avoid latencies
            Utils.GCKFM.forceNextCheckEnemy = true;

            //We assign the pack to the new target ....
            Utils.GCKFM.manualAllocatePack(PID, target);

            //Sound and visual animation
            SoundDefOf.DraftOn.PlayOneShotOnCamera();
            FleckMaker.ThrowDustPuffThick(pos.ToVector3Shifted(), cmap, 4.0f, Color.red);
        }


        [DebuggerHidden]
        private IEnumerable<Thing> KillablesInCell(IntVec3 c)
        {
            if (!c.Fogged(Map))
            {
                var thingList = c.GetThingList(Map);
                for (var i = 0; i < thingList.Count; i++)
                {
                    if (CanDesignateThing(thingList[i]).Accepted)
                    {
                        yield return thingList[i];
                    }
                }
            }
        }

        private IntVec3 pos;
        private Thing target;
        private Map cmap;
        private string PID;
    }
}
