using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace aRandomKiwi.KFM
{
    public class Designator_Kill : Designator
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
                return DefDatabase<DesignationDef>.GetNamed(Utils.killDesignation);
            }
        }

        public Designator_Kill()
        {
            defaultLabel = "KFM_DesignatorKillLabel".Translate();
            defaultDesc = "KFM_DesignatorKillDesc".Translate();
            icon = ContentFinder<Texture2D>.Get("UI/Designators/KillDesignation");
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
            //We force the call of the next checkEnemy
            Utils.GCKFM.forceNextCheckEnemy = true;

            /*foreach (PawnKindDef kind in (from p in this.justDesignated
                                          select p.kindDef).Distinct<PawnKindDef>())
                                          
            {
                this.ShowDesignationWarnings(this.justDesignated.First((Pawn x) => x.kindDef == kind));
            }
            this.justDesignated.Clear();*/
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