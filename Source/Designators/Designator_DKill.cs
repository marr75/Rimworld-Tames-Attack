using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace aRandomKiwi.KFM
{
    public class Designator_DKill : Designator
    {
        private List<Thing> justDesignated = new List<Thing>();

        public override int DraggableDimensions
        {
            get
            {
                return 2;
            }
        }

        protected override DesignationDef Designation
        {
            get
            {
                return DefDatabase<DesignationDef>.GetNamed(Utils.dKillDesignation);
            }
        }

        public Designator_DKill()
        {
            defaultLabel = "KFM_DesignatorDKillLabel".Translate();
            defaultDesc = "KFM_DesignatorDKillDesc".Translate();
            icon = ContentFinder<Texture2D>.Get("UI/Designators/DKillDesignation");
            soundDragSustain = SoundDefOf.Designate_DragStandard;
            soundDragChanged = SoundDefOf.Designate_DragStandard_Changed;
            useMouseIcon = true;
            soundSucceeded = SoundDefOf.Designate_Claim;
            hotKey = KeyBindingDefOf.Misc7;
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

        protected override bool RemoveAllDesignationsAffects(LocalTargetInfo target)
        {
            return base.RemoveAllDesignationsAffects(target);
        }


        public override void DesignateSingleCell(IntVec3 loc)
        {
            foreach (var current in KillablesInCell(loc))
            {
                DesignateThing(current);
            }
        }

        public override AcceptanceReport CanDesignateThing(Thing t)
        {
            if ( Utils.isValidEnemy(t) && Map.designationManager.DesignationOn(t, Designation) == null)
            {
                return true;
            }
            return false;
        }

        public override void DesignateThing(Thing t)
        {
            Map.designationManager.RemoveAllDesignationsOn(t);
            Map.designationManager.AddDesignation(new Designation(t, Designation));
            justDesignated.Add(t);
        }

        protected override void FinalizeDesignationSucceeded()
        {
            base.FinalizeDesignationSucceeded();
            //We cancel the potential packs targetting the thing
            foreach (var t in justDesignated)
            {
                //Obtaining PID of packs targeting a DO NOT KILL target
                var PID = Utils.GCKFM.getPawnPackTargetedPID(t);
                if (PID != null)
                {
                    foreach (var cpid in PID)
                    {
                        //If the packs target the selection, we stand them up
                        if (PID.Count() != 0)
                        {
                            Utils.GCKFM.cancelCurrentPack(t.Map, cpid);
                        }
                    }
                }
            }
            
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
    }
}