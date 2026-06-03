using UnityEngine;
using MarsSurvive.Core;
using MarsSurvive.ResourceSystem;

namespace MarsSurvive.Diagnostics
{
    public class ResourceSyncValidator : MonoBehaviour
    {
        public float ValidationInterval = 1f;
        private float nextValidationTime;

        private ResourceManager resourceManager;

        private void Start()
        {
            resourceManager = ResourceManager.Instance;
        }

        private void Update()
        {
            if (Time.time >= nextValidationTime)
            {
                ValidateSync();
                nextValidationTime = Time.time + ValidationInterval;
            }
        }

        private void ValidateSync()
        {
            if (resourceManager == null) return;

            var water = resourceManager.GetResource(ResourceType.Water);
            var oxygen = resourceManager.GetResource(ResourceType.Oxygen);
            var food = resourceManager.GetResource(ResourceType.Food);

            string log = $"=== Resource Sync Validation ===\n";
            log += $"Water: {water.CurrentAmount:F2}/{water.MaxCapacity} | Prod: {water.ProductionRate:F4} | Cons: {water.ConsumptionRate:F4} | Net: {(water.ProductionRate - water.ConsumptionRate):F4}\n";
            log += $"Oxygen: {oxygen.CurrentAmount:F2}/{oxygen.MaxCapacity} | Prod: {oxygen.ProductionRate:F4} | Cons: {oxygen.ConsumptionRate:F4} | Net: {(oxygen.ProductionRate - oxygen.ConsumptionRate):F4}\n";
            log += $"Food: {food.CurrentAmount:F2}/{food.MaxCapacity} | Prod: {food.ProductionRate:F4} | Cons: {food.ConsumptionRate:F4} | Net: {(food.ProductionRate - food.ConsumptionRate):F4}\n";

            bool waterCritical = water.IsCritical();
            bool oxygenCritical = oxygen.IsCritical();
            bool foodCritical = food.IsCritical();

            log += $"\nCritical Status:\n";
            log += $"Water Critical: {waterCritical} ({(water.GetPercentage() * 100):F1}%)\n";
            log += $"Oxygen Critical: {oxygenCritical} ({(oxygen.GetPercentage() * 100):F1}%)\n";
            log += $"Food Critical: {foodCritical} ({(food.GetPercentage() * 100):F1}%)\n";

            if (waterCritical || oxygenCritical || foodCritical)
            {
                log += "\n⚠️  CRITICAL RESOURCE DETECTED - Crew health should be decaying!";
            }

            Debug.Log(log);
        }
    }
}
