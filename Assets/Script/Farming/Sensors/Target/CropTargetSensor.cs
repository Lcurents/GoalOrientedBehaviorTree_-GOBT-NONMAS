using CrashKonijn.Agent.Core;
using CrashKonijn.Agent.Runtime;
using CrashKonijn.Goap.Core;
using CrashKonijn.Goap.Runtime;
using FarmingGoap.Behaviours;
using UnityEngine;

namespace FarmingGoap.Sensors.Target
{
    [GoapId("Farming-CropTargetSensor")]
    public class CropTargetSensor : LocalTargetSensorBase
    {
        [SerializeField] private bool enableDebugLog = true;
        
        // Track which agents already got the warning to avoid log spam.
        private System.Collections.Generic.HashSet<GameObject> nullWarned = new System.Collections.Generic.HashSet<GameObject>();

        public override void Created()
        {
        }

        public override void Update()
        {
        }

        public override ITarget Sense(IActionReceiver agent, IComponentReference references, ITarget existingTarget)
        {
            GameObject agentObject = agent.Transform.gameObject;
            var intent = agentObject.GetComponent<FarmingIntent>();

            if (intent != null && intent.TryGetTargetCrop(out var crop))
            {
                nullWarned.Remove(agentObject);

                if (enableDebugLog)
                    FarmLog.Sensor(agentObject.name, $"Target={crop.name} (utility intent)");

                return new TransformTarget(crop.transform);
            }

            if (enableDebugLog && !nullWarned.Contains(agentObject))
            {
                FarmLog.Sensor(agentObject.name, "Target=NULL (no farming intent)");
                nullWarned.Add(agentObject);
            }

            return null;
        }
    }
}
