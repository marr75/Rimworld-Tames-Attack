using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace aRandomKiwi.KFM
{
	public class JobDriver_GroupToPoint : JobDriver
	{

		public override void ExposeData()
		{
			base.ExposeData();
            Scribe_Values.Look(ref mapUID, "KFM_GTP_mapUID", -1);
            Scribe_Values.Look(ref groupPoint, "KFM_GTP_groupPoint");
        }


		public override bool TryMakePreToilReservations(bool errorOnFailed)
		{
            var ck = Utils.getCachedCKilling(pawn);
            //Unique ID save of the map
            mapUID = pawn.Map.uniqueID;
            //Unit marking as assigned for killing
            ck.KFM_affected = true;

            return true;
        }


		protected override IEnumerable<Toil> MakeNewToils()
		{
            AddFinishAction(delegate
			{
				Map.attackTargetsCache.UpdateTarget(pawn);
                OnEndKillingTarget();
            });
            //Avoid rotation towards the pawn target we define the rotation target towards an undefined index
            rotateToFace = TargetIndex.C;
            job.playerForced = true;

            //Restauration Map universellement
            Map cmap = null;
            foreach (var x in Find.Maps)
            {
                if (x.uniqueID == mapUID)
                {
                    cmap = x;
                    var ck = Utils.getCachedCKilling(pawn);
                    //PMID definition
                    if (ck != null)
                        PMID = Utils.GCKFM.getPackMapID(cmap, ck.KFM_PID);
                    break;
                }
            }

            if (cmap == null)
            {
                //Log.Message("ERROR MAP NULL");
                yield break;
            }

            var initToil = new Toil();
            initToil.AddFinishAction(delegate {
                //Map restoration universally
                Map cmap2 = null;
                foreach (var x in Find.Maps)
                {
                    if (x.uniqueID == mapUID)
                        cmap2 = x;
                }
            });
            yield return initToil;

            //if applicable Waiting until all members have arrived (at the leader's point)

            //Move to the coordinates of the grouping point
            var updatePos = new Toil();
            var nothing = new Toil();
            var gotoWaitingPoint = Toils_Goto.
                GotoCell(TargetIndex.A, PathEndMode.ClosestTouch).FailOn(OnEndGroupMode).JumpIf(delegate
                {
                    if (Find.TickManager.TicksGame % 100 == 0)
                    {
                        var ck = Utils.getCachedCKilling(pawn);
                        //If change of destination point meanwhile change of position
                        var point = pawn.Position;
                        if (ck != null)
                             point = Utils.GCKFM.getGroupPoint(cmap, ck.KFM_PID);
                        return !groupPoint.Equals(point);
                    }
                    else
                        return false;
                }, updatePos);
            yield return gotoWaitingPoint;
            var setSkin = new Toil();
            setSkin.initAction = delegate
            {
                pawn.Rotation = Rot4.South;
            };
            yield return setSkin;
            yield return Toils_General.Wait(35);

            //If necessary, change of destination
            updatePos.initAction = delegate {
                 var ck = Utils.getCachedCKilling(pawn);
                 //Obtaining waiting point
                 var point = Utils.GCKFM.getGroupPoint(cmap, ck.KFM_PID);

                 if (!OnEndGroupMode() && !groupPoint.Equals(point) && point.x >= 0) {
                     var pointDec = new IntVec3(point.ToVector3());
                     Utils.setRandomChangeToVector(ref pointDec, 0, 4);
                     groupPoint = point;

                     //Generation of a close version to actually place the animal
                     job.targetA = new LocalTargetInfo(CellFinder.RandomSpawnCellForPawnNear(pointDec, cmap));
                    JumpToToil(gotoWaitingPoint);
                 }
            };
            yield return updatePos;
            yield return Toils_Jump.Jump(setSkin);
            
            yield return nothing;

        }

        public bool OnEndGroupMode()
        {
            var ck = Utils.getCachedCKilling(pawn);
            return !Utils.GCKFM.isPackInGroupMode(pawn.Map, ck.KFM_PID);
        }

        /*
         *  Action summoned when the target is dead or the canvas abruptly ends
         */
        private void OnEndKillingTarget()
        {
            var ck = Utils.getCachedCKilling(pawn);
            ////Log.Message("Arret du JOB KILL "+this.job.GetUniqueLoadID());
            //Animal demobilization
            ck.KFM_affected = false;
        }

        public int mapUID;
        public IntVec3 groupPoint;
        public IntVec3 groupPointDec;
        public bool manualStop = false;
        public string PMID; 

        public const TargetIndex TargetInd = TargetIndex.A;
		private const TargetIndex CorpseInd = TargetIndex.A;
	}
}
