using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace aRandomKiwi.KFM
{
    [StaticConstructorOnStartup]
    static class DrawUtils
    {
        static DrawUtils()
        {

        }

        public static void DrawRadiusRingEx(IntVec3 center, float radius)
        {
            ringDrawCells.Clear();
            var num = GenRadial.NumCellsInRadius(radius);
            for (var i = 0; i < num; i++)
            {
                ringDrawCells.Add(center + GenRadial.RadialPattern[i]);
            }
            DrawFieldEdgesEx(ringDrawCells);
        }

        public static void DrawFieldEdgesEx(List<IntVec3> cells)
        {
            DrawFieldEdgesEx(cells, Color.white);
        }

        public static void DrawFieldEdges(List<IntVec3> cells)
        {
            DrawFieldEdgesEx(cells, Color.white);
        }

        public static void DrawFieldEdgesEx(List<IntVec3> cells, Color color)
        {
            var currentMap = Find.CurrentMap;
            var material = MaterialPool.MatFrom(new MaterialRequest
            {
                shader = ShaderDatabase.Transparent,
                color = color,
                BaseTexPath = "UI/Overlays/TargetHL"
            });
            material.GetTexture("_MainTex").wrapMode = TextureWrapMode.Clamp;
            if (fieldGrid == null)
            {
                fieldGrid = new BoolGrid(currentMap);
            }
            else
            {
                fieldGrid.ClearAndResizeTo(currentMap);
            }
            var x = currentMap.Size.x;
            var z = currentMap.Size.z;
            var count = cells.Count;
            for (var i = 0; i < count; i++)
            {
                if (cells[i].InBounds(currentMap))
                {
                    fieldGrid[cells[i].x, cells[i].z] = true;
                }
            }
            for (var j = 0; j < count; j++)
            {
                var c = cells[j];
                if (c.InBounds(currentMap))
                {
                    rotNeeded[0] = (c.z < z - 1 && !fieldGrid[c.x, c.z + 1]);
                    rotNeeded[1] = (c.x < x - 1 && !fieldGrid[c.x + 1, c.z]);
                    rotNeeded[2] = (c.z > 0 && !fieldGrid[c.x, c.z - 1]);
                    rotNeeded[3] = (c.x > 0 && !fieldGrid[c.x - 1, c.z]);
                    for (var k = 0; k < 4; k++)
                    {
                        if (rotNeeded[k])
                        {
                            var plane = MeshPool.plane10;
                            var position = c.ToVector3ShiftedWithAltitude(AltitudeLayer.MetaOverlays);
                            var rot = new Rot4(k);
                            Graphics.DrawMesh(plane, position, rot.AsQuat, material, 0);
                        }
                    }
                }
            }
        }


        static public void RenderMouseoverTarget()
        {
            var position = UI.MouseCell().ToVector3ShiftedWithAltitude(AltitudeLayer.MetaOverlays);
            Graphics.DrawMesh(MeshPool.plane10, position, Quaternion.identity, Utils.texAttackTarget, 0);
        }

        private static List<IntVec3> ringDrawCells = new List<IntVec3>();
        private static BoolGrid fieldGrid;
        private static bool[] rotNeeded = new bool[4];

    }
}