using System.Collections.Generic;
using System.Reflection;
using RimWorld;
using Verse;

namespace SpecialAnimalFeed
{
    public class HediffCompProperties_YieldBoost : HediffCompProperties
    {
        // 2 = twice as fast. Set in the HediffDef XML.
        public float multiplier = 2f;

        public HediffCompProperties_YieldBoost()
        {
            compClass = typeof(HediffComp_YieldBoost);
        }
    }

    /// <summary>
    /// Speeds up milk, wool (CompHasGatherableBodyResource.fullness) and eggs
    /// (CompEggLayer.eggProgress) while the hediff is on the pawn.
    /// Instead of copying the vanilla conditions, it measures how much the vanilla
    /// comp advanced since the last tick and adds (multiplier - 1) times that.
    /// </summary>
    public class HediffComp_YieldBoost : HediffComp
    {
        private class Tracked
        {
            public ThingComp comp;
            public FieldInfo field;
            public float last = -1f;
        }

        private static readonly FieldInfo FullnessField =
            typeof(CompHasGatherableBodyResource).GetField("fullness", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

        private static readonly FieldInfo EggProgressField =
            typeof(CompEggLayer).GetField("eggProgress", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

        private List<Tracked> tracked;

        private HediffCompProperties_YieldBoost Props => (HediffCompProperties_YieldBoost)props;

        private void Init()
        {
            tracked = new List<Tracked>();
            List<ThingComp> comps = Pawn.AllComps;
            for (int i = 0; i < comps.Count; i++)
            {
                ThingComp c = comps[i];
                if (c is CompHasGatherableBodyResource && FullnessField != null)
                {
                    tracked.Add(new Tracked { comp = c, field = FullnessField });
                }
                else if (c is CompEggLayer && EggProgressField != null)
                {
                    tracked.Add(new Tracked { comp = c, field = EggProgressField });
                }
            }
        }

        public override void CompPostTick(ref float severityAdjustment)
        {
            if (!Pawn.Spawned)
            {
                return;
            }
            if (tracked == null)
            {
                Init();
            }

            float extraFactor = Props.multiplier - 1f;
            for (int i = 0; i < tracked.Count; i++)
            {
                Tracked t = tracked[i];
                float current = (float)t.field.GetValue(t.comp);
                if (t.last >= 0f && extraFactor > 0f)
                {
                    float gained = current - t.last;
                    // gained <= 0 means it was gathered/reset or is not progressing.
                    if (gained > 0f && current < 1f)
                    {
                        current = current + gained * extraFactor;
                        if (current > 1f)
                        {
                            current = 1f;
                        }
                        t.field.SetValue(t.comp, current);
                    }
                }
                t.last = current;
            }
        }
    }
}
