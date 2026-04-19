using CrashKonijn.Agent.Core;
using CrashKonijn.Agent.Runtime;
using CrashKonijn.Goap.Core;
using CrashKonijn.Goap.Runtime;
using FarmingGoap.Behaviours;

namespace FarmingGoap.Sensors.World
{
    /// <summary>
    /// Per-agent sensor: reads the growth stage of the crop chosen by this agent's utility intent.
    /// </summary>
    [GoapId("Farming-CropGrowthStageSensor")]
    public class CropGrowthStageSensor : LocalWorldSensorBase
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

            return crop.GrowthStage;
        }
    }
}
