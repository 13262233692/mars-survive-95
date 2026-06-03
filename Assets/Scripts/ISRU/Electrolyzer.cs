using UnityEngine;
using MarsSurvive.Core;
using MarsSurvive.ResourceSystem;

namespace MarsSurvive.ISRU
{
    public class Electrolyzer : BaseDevice
    {
        [Header("Electrolysis Settings")]
        public float WaterConsumptionRate = 0.05f;
        public float OxygenProductionRate = 0.04f;
        public float HydrogenProductionRate = 0.01f;

        private Resource water;
        private Resource oxygen;
        private Resource energy;

        protected override void Start()
        {
            base.Start();
            InitializeResources();
        }

        private void InitializeResources()
        {
            if (resourceManager != null)
            {
                water = resourceManager.GetResource(ResourceType.Water);
                oxygen = resourceManager.GetResource(ResourceType.Oxygen);
                energy = resourceManager.GetResource(ResourceType.Energy);
            }
        }

        protected override void ProcessDevice(float deltaTime)
        {
            if (water == null || oxygen == null || energy == null)
            {
                InitializeResources();
                return;
            }

            float actualEnergy = EnergyConsumption * Efficiency * deltaTime;
            float waterInput = WaterConsumptionRate * Efficiency * deltaTime;
            float oxygenProductionRate = OxygenProductionRate * Efficiency;

            if (energy.CurrentAmount >= actualEnergy && water.CurrentAmount >= waterInput)
            {
                water.ConsumeAmount(waterInput);
                energy.ConsumeAmount(actualEnergy);
                resourceManager.RegisterDeviceProduction(DeviceName + GetInstanceID(), ResourceType.Oxygen, oxygenProductionRate);
            }
            else
            {
                resourceManager.UnregisterDeviceProduction(DeviceName + GetInstanceID(), ResourceType.Oxygen);
            }
        }

        protected override void OnDisable()
        {
            if (resourceManager != null)
            {
                resourceManager.UnregisterDeviceProduction(DeviceName + GetInstanceID(), ResourceType.Oxygen);
            }
            base.OnDisable();
        }
    }
}
