using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace aRandomKiwi.KFM
{
    public class Designator_Rally : Designator_Zone
    {
        public Designator_Rally()
        {
            defaultLabel = "KFM_DesignatorRallyLabel".Translate();
            defaultDesc = "KFM_DesignatorRallyDesc".Translate();
            soundDragSustain = SoundDefOf.Designate_DragAreaDelete;
            soundDragChanged = null;
            soundSucceeded = SoundDefOf.Designate_ZoneDelete;
            useMouseIcon = true;
            icon = ContentFinder<Texture2D>.Get("UI/Designators/Flag");
            hotKey = KeyBindingDefOf.Misc4;
        }

        public override void SelectedUpdate()
        {
            base.SelectedUpdate();
            drawCircle(UI.MouseCell());

            //If defined drawing of the current zone
            var cur = Utils.GCKFM.getRallyPoint(Find.CurrentMap.GetUniqueLoadID());
            if(cur.x >= 0 )
                drawCircle(cur);
        }

        private void drawCircle(IntVec3 pos)
        {
            DrawUtils.DrawRadiusRingEx(pos, 6f);
            //GenDraw.DrawCircleOutline(pos.ToVector3(), 12f,SimpleColor.Red);
        }

        public override AcceptanceReport CanDesignateCell(IntVec3 sq)
        {
            if (!sq.InBounds(Map))
            {
                return false;
            }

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

            Utils.GCKFM.setRallyPoint(Find.CurrentMap.GetUniqueLoadID(), pos);
            //We delete the cached rect
            Utils.cachedRallyRect = new CellRect(-1,-1,0,0);
        }

        private IntVec3 pos;
        private Map cmap;
    }
}

