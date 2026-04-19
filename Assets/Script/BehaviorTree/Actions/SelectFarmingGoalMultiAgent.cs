using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using CrashKonijn.Goap.Runtime;
using FarmingGoap.Behaviours;
using FarmingGoap.Brain;
using FarmingGoap.Goals;
using UnityEngine;
using System.Text;

namespace FarmingGoap.BehaviorTree
{
    /// <summary>
    /// Non-MAS farming goal selection.
    /// Calculates utility for all crops and writes direct per-agent intent for GOAP.
    /// </summary>
    [TaskCategory("GOAP/Farming")]
    [TaskDescription("Non-MAS farming goal selection with direct utility intent")]
    public class SelectFarmingGoalMultiAgent : Action
    {
        [UnityEngine.Tooltip("Enable debug logging?")]
        public SharedBool enableDebugLog = true;
        
        private GoapActionProvider actionProvider;
        private NPCStats stats;
        private FarmingIntent farmingIntent;
        private string lastSelectedGoal = "";
        private CropBehaviour lastTargetCrop = null;
        
        public override void OnAwake()
        {
            actionProvider = Owner.GetComponent<GoapActionProvider>();
            stats = Owner.GetComponent<NPCStats>();
            farmingIntent = Owner.GetComponent<FarmingIntent>();

            if (farmingIntent == null)
                farmingIntent = Owner.gameObject.AddComponent<FarmingIntent>();
        }
        
        public override TaskStatus OnUpdate()
        {
            if (actionProvider == null || stats == null || farmingIntent == null)
            {
                FarmLog.SystemError($"{Owner.name} - SelectFarmingGoalMultiAgent: Missing GoapActionProvider, NPCStats, or FarmingIntent!");
                return TaskStatus.Failure;
            }

            if (actionProvider.AgentType == null)
                return TaskStatus.Failure;

            var allCrops = Object.FindObjectsByType<CropBehaviour>(FindObjectsSortMode.None);
            
            if (allCrops.Length == 0)
            {
                farmingIntent.ClearIntent();
                if (enableDebugLog.Value)
                    FarmLog.GoalWarn(Owner.name, "No crops found in scene");
                return TaskStatus.Failure;
            }
            
            if (enableDebugLog.Value && Time.frameCount % 600 == 0) // Every 10 seconds
            {
                FarmLog.System($"Scene has {allCrops.Length} crops active");
            }

            Vector3 agentPos = Owner.transform.position;

            float bestPlantingUtility = float.MinValue;
            float bestWateringUtility = float.MinValue;
            float bestHarvestingUtility = float.MinValue;
            
            CropBehaviour bestPlantingCrop = null;
            CropBehaviour bestWateringCrop = null;
            CropBehaviour bestHarvestingCrop = null;

            StringBuilder utilityTable = enableDebugLog.Value ? new StringBuilder() : null;

            foreach (var crop in allCrops)
            {
                if (crop == null)
                    continue;

                int stage = crop.GrowthStage;

                float plantU = UtilityCalculator.CalculatePlantingUtility(
                    stats.Energy, stats.Hunger, stage,
                    stats.WeightEnergy, stats.WeightHunger, stats.GoalBenefitPlanting);
                    
                float waterU = UtilityCalculator.CalculateWateringUtility(
                    stats.Energy, stats.Hunger, stage,
                    stats.WeightEnergy, stats.WeightHunger, stats.GoalBenefitWatering);
                    
                float harvestU = UtilityCalculator.CalculateHarvestingUtility(
                    stats.Energy, stats.Hunger, stage,
                    stats.WeightEnergy, stats.WeightHunger, stats.GoalBenefitHarvesting);

                float distance = Vector3.Distance(agentPos, crop.transform.position);
                float normalizedDist = Mathf.Clamp01(distance / 50f);
                float distanceBonus = 0.15f * (1f - normalizedDist);

                if (plantU > -999f) plantU += distanceBonus;
                if (waterU > -999f) waterU += distanceBonus;
                if (harvestU > -999f) harvestU += distanceBonus;

                if (utilityTable != null)
                {
                    utilityTable.AppendLine(
                        $"    {crop.name} (Stage={stage}, Dist={distance:F1}): " +
                        $"Plant={FarmLog.U(plantU)} | Water={FarmLog.U(waterU)} | Harvest={FarmLog.U(harvestU)}");
                }

                if (plantU > bestPlantingUtility && plantU > -999f)
                {
                    bestPlantingUtility = plantU;
                    bestPlantingCrop = crop;
                }

                if (waterU > bestWateringUtility && waterU > -999f)
                {
                    bestWateringUtility = waterU;
                    bestWateringCrop = crop;
                }

                if (harvestU > bestHarvestingUtility && harvestU > -999f)
                {
                    bestHarvestingUtility = harvestU;
                    bestHarvestingCrop = crop;
                }
            }

            float maxUtility = Mathf.Max(bestPlantingUtility, bestWateringUtility, bestHarvestingUtility);

            if (maxUtility <= -999f)
            {
                farmingIntent.ClearIntent();

                if (enableDebugLog.Value && Time.frameCount % 120 == 0)
                {
                    FarmLog.GoalWarn(Owner.name, $"NO VALID GOAL | Total={allCrops.Length}");
                }
                return TaskStatus.Failure;
            }

            string selectedGoal = "";
            CropBehaviour targetCrop = null;

            if (maxUtility == bestPlantingUtility)
            {
                selectedGoal = "PlantingGoal";
                targetCrop = bestPlantingCrop;
            }
            else if (maxUtility == bestWateringUtility)
            {
                selectedGoal = "WateringGoal";
                targetCrop = bestWateringCrop;
            }
            else // harvesting
            {
                selectedGoal = "HarvestingGoal";
                targetCrop = bestHarvestingCrop;
            }

            if (targetCrop == null)
            {
                farmingIntent.ClearIntent();
                return TaskStatus.Failure;
            }

            farmingIntent.SetIntent(targetCrop, selectedGoal, maxUtility);

            if (selectedGoal == "PlantingGoal")
            {
                actionProvider.RequestGoal<PlantingGoal>();
            }
            else if (selectedGoal == "WateringGoal")
            {
                actionProvider.RequestGoal<WateringGoal>();
            }
            else
            {
                actionProvider.RequestGoal<HarvestingGoal>();
            }

            if ((lastSelectedGoal != selectedGoal || lastTargetCrop != targetCrop) && enableDebugLog.Value)
            {
                if (utilityTable != null && utilityTable.Length > 0)
                {
                    FarmLog.Utility(Owner.name, $"Evaluation (E={stats.Energy:F0}, H={stats.Hunger:F0}):\n{utilityTable}    >> BEST: {selectedGoal} -> {targetCrop.name} (U={maxUtility:F3})");
                }

                FarmLog.Goal(Owner.name, $"SELECT {selectedGoal} -> {targetCrop.name} | U={maxUtility:F3} | Stage={targetCrop.GrowthStage}");
                lastSelectedGoal = selectedGoal;
                lastTargetCrop = targetCrop;
            }

            return TaskStatus.Success;
        }
    }
}
