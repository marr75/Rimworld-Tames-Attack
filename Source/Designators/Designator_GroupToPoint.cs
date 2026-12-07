using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace aRandomKiwi.KFM
{
    public class Designator_GroupToPoint : Designator_Zone
    {
        public Designator_GroupToPoint(string PID, Func<IntVec3, bool> onPointSelected)
        {
            this.PID = PID;
            defaultLabel = "KFM_GroupPack".Translate();
            defaultDesc = "KFM_GroupPackDesc".Translate();
            soundDragSustain = SoundDefOf.Designate_DragAreaDelete;
            soundDragChanged = null;
            soundSucceeded = SoundDefOf.Designate_ZoneDelete;
            useMouseIcon = true;
            this.onPointSelected = onPointSelected;
            icon = ContentFinder<Texture2D>.Get("UI/Designators/Regroup");
            hotKey = KeyBindingDefOf.Misc4;
        }

        public override AcceptanceReport CanDesignateCell(IntVec3 sq)
        {
            if (!sq.InBounds(Map))
            {
                return false;
            }
            if (!sq.Walkable(Current.Game.CurrentMap))
                return false;
            //Check if all pack members can access the point
            if (!Utils.GCKFM.canPackMembersReach(Current.Game.CurrentMap, PID, sq))
                return false;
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

            //We call the delegate by passing him the coordinates
            onPointSelected(pos);

            //Sound and visual animation
            SoundDefOf.DraftOn.PlayOneShotOnCamera();
            FleckMaker.ThrowDustPuffThick(pos.ToVector3Shifted(), cmap, 4.0f, Color.red);
        }

        private Func<IntVec3,bool> onPointSelected;
        private IntVec3 pos;
        private Map cmap;
        private string PID;
    }
}
