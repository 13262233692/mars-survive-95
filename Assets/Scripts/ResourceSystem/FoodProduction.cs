using UnityEngine;
using MarsSurvive.Core;

namespace MarsSurvive.ResourceSystem
{
    public class FoodProduction : BaseDevice
    {
        [Header("Hydroponics Settings")]
        public float FoodProductionRate = 0.02f;
        public float WaterConsumptionRate = 0.01f;
        public float CO2ConsumptionRate = 0.005f;
        public float WasteProductionRate = 0.003f;

        private Resource food;
        private Resource water;
        private Resource co2;
        private Resource waste;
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
                food = resourceManager.GetResource(ResourceType.Food);
                water = resourceManager.GetResource(ResourceType.Water);
                co2 = resourceManager.GetResource(ResourceType.CarbonDioxide);
                waste = resourceManager.GetResource(ResourceType.Waste);
                energy = resourceManager.GetResource(ResourceType.Energy);
            }
        }

        protected override void ProcessDevice(float deltaTime)
        {
            if (food == null || water == null || co2 == null || waste == null || energy == null)
            {
                InitializeResources();
                return;
            }

            float actualEnergy = EnergyConsumption * Efficiency * deltaTime;
            float foodProductionRate = FoodProductionRate * Efficiency;
            float actualWater = WaterConsumptionRate * Efficiency * deltaTime;
            float actualCO2 = CO2ConsumptionRate * Efficiency * deltaTime;
            float wasteProductionRate = WasteProductionRate * Efficiency;

            if (energy.CurrentAmount >= actualEnergy && water.CurrentAmount >= actualWater && co2.CurrentAmount >= actualCO2)
            {
                water.ConsumeAmount(actualWater);
                co2.ConsumeAmount(actualCO2);
                energy.ConsumeAmount(actualEnergy);
                resourceManager.RegisterDeviceProduction(DeviceName + GetInstanceID(), ResourceType.Food, foodProductionRate);
                resourceManager.RegisterDeviceProduction(DeviceName + GetInstanceID() + "_waste", ResourceType.Waste, wasteProductionRate);
            }
            else
            {
                resourceManager.UnregisterDeviceProduction(DeviceName + GetInstanceID(), ResourceType.Food);
                resourceManager.UnregisterDeviceProduction(DeviceName + GetInstanceID() + "_waste", ResourceType.Waste);
            }
        }

        protected override void OnDeviceStopped()
        {
            if (resourceManager != null)
            {
                resourceManager.UnregisterDeviceProduction(DeviceName + GetInstanceID(), ResourceType.Food);
                resourceManager.UnregisterDeviceProduction(DeviceName + GetInstanceID() + "_waste", ResourceType.Waste);
            }
            base.OnDeviceStopped();
        }

        protected override void OnDisable()
        {
            OnDeviceStopped();
            base.OnDisable();
        }

        public float GetActualFoodProduction()
        {
            if (Status != DeviceStatus.Operational || !IsActive) return 0f;
            return FoodProductionRate * Efficiency;
        }
    }
}
