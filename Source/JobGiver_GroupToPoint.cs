using Verse;
using Verse.AI;

namespace aRandomKiwi.KFM
{
    internal class JobGiver_GroupToPoint : ThinkNode_JobGiver
    {
        public override ThinkNode DeepCopy(bool resolve = true)
        {
            return (JobGiver_EnemyKill)base.DeepCopy(resolve);
        }

        protected override Job TryGiveJob(Pawn pawn)
        {
            var jobName = "KFM_GroupToPoint";
            Comp_Killing ch;
            ch = Utils.getCachedCKilling(pawn);

            if (pawn == null || !ch.killEnabled() || !Utils.GCKFM.isPackInGroupMode(pawn.Map, ch.KFM_PID))
                return null;

            return new Job(DefDatabase<JobDef>.GetNamed(jobName), ch.KFM_groupWaitingPointDec);
        }

        private const float MinDistFromEnemy = 27f;
    }
}
