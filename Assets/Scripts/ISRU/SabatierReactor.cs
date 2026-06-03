using UnityEngine;
using MarsSurvive.Core;
using MarsSurvive.ResourceSystem;

namespace MarsSurvive.ISRU
{
    public class SabatierReactor : BaseDevice
    {
        [Header("Sabatier Reaction Settings")]
        public float CO2ConsumptionRate = 0.06f;
        public float HydrogenConsumptionRate = 0.02f;
        public float MethaneProductionRate = 0.04f;
        public float WaterProductionRate = 0.05f;

        private Resource co2;
        private Resource water;
        private Resource energy;
        private Resource waste;

        protected override void Start()
        {
            base.Start();
            InitializeResources();
        }

        private void InitializeResources()
        {
            if (resourceManager != null)
            {
                co2 = resourceManager.GetResource(ResourceType.CarbonDioxide);
                water = resourceManager.GetResource(ResourceType.Water);
                energy = resourceManager.GetResource(ResourceType.Energy);
                waste = resourceManager.GetResource(ResourceType.Waste);
            }
        }

        protected override void ProcessDevice(float deltaTime)
        {
            if (co2 == null || water == null || energy == null)
            {
                InitializeResources();
                return;
            }

            float actualEnergy = EnergyConsumption * Efficiency * deltaTime;
            float co2Input = CO2ConsumptionRate * Efficiency * deltaTime;
            float waterProductionRate = WaterProductionRate * Efficiency;
            float wasteProductionRate = MethaneProductionRate * Efficiency;

            if (energy.CurrentAmount >= actualEnergy && co2.CurrentAmount >= co2Input)
            {
                co2.ConsumeAmount(co2Input);
                energy.ConsumeAmount(actualEnergy);
                resourceManager.RegisterDeviceProduction(DeviceName + GetInstanceID(), ResourceType.Water, waterProductionRate);
                resourceManager.RegisterDeviceProduction(DeviceName + GetInstanceID() + "_waste", ResourceType.Waste, wasteProductionRate);
            }
            else
            {
                resourceManager.UnregisterDeviceProduction(DeviceName + GetInstanceID(), ResourceType.Water);
                resourceManager.UnregisterDeviceProduction(DeviceName + GetInstanceID() + "_waste", ResourceType.Waste);
            }
        }

        protected override void OnDisable()
        {
            if (resourceManager != null)
            {
                resourceManager.UnregisterDeviceProduction(DeviceName + GetInstanceID(), ResourceType.Water);
                resourceManager.UnregisterDeviceProduction(DeviceName + GetInstanceID() + "_waste", ResourceType.Waste);
            }
            base.OnDisable();
        }
    }
}
