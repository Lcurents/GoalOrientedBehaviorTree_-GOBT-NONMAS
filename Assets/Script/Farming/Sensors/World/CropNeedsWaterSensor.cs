using CrashKonijn.Agent.Core;
using CrashKonijn.Agent.Runtime;
using CrashKonijn.Goap.Core;
using CrashKonijn.Goap.Runtime;
using FarmingGoap.Behaviours;

namespace FarmingGoap.Sensors.World
{
    /// <summary>
    /// Per-agent sensor: checks if this agent's utility-selected crop needs water.
    /// Returns 1 if crop explicitly needs water (stage 2), 0 otherwise.
    /// </summary>
    [GoapId("Farming-CropNeedsWaterSensor")]
    public class CropNeedsWaterSensor : LocalWorldSensorBase
    {
        public override void Created()
        {
        }

        public override void Update()
        {
        }

        public override SenseValue Sense(IActionReceiver agent, IComponentReference references)
        {
            var intent = agent.Transform.gameObject.GetComponent<FarmingIntent>();
            if (intent == null)
                return 0;

            if (!intent.TryGetTargetCrop(out var crop))
                return 0;

            return crop.NeedsWater ? 1 : 0;
        }
    }
}
