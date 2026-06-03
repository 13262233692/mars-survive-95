using UnityEngine;
using MarsSurvive.Core;

namespace MarsSurvive.ResourceSystem
{
    public class OxygenCycle : BaseDevice
    {
        [Header("Oxygen Production Settings")]
        public float OxygenProductionRate = 0.08f;
        public float CO2ConsumptionRate = 0.07f;
        public float WaterConsumptionRate = 0.005f;

        private Resource oxygen;
        private Resource co2;
        private Resource water;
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
                oxygen = resourceManager.GetResource(ResourceType.Oxygen);
                co2 = resourceManager.GetResource(ResourceType.CarbonDioxide);
                water = resourceManager.GetResource(ResourceType.Water);
                energy = resourceManager.GetResource(ResourceType.Energy);
            }
        }

        protected override void ProcessDevice(float deltaTime)
        {
            if (oxygen == null || co2 == null || water == null || energy == null)
            {
                InitializeResources();
                return;
            }

            if (!CanOperate())
            {
                resourceManager.UnregisterDeviceProduction(DeviceName + GetInstanceID(), ResourceType.Oxygen);
                return;
            }

            float oxygenProductionRate = OxygenProductionRate * Efficiency;
            float actualCO2 = CO2ConsumptionRate * Efficiency * deltaTime;
            float actualWater = WaterConsumptionRate * Efficiency * deltaTime;
            float actualEnergy = EnergyConsumption * Efficiency * deltaTime;

            if (co2.CurrentAmount >= actualCO2 && water.CurrentAmount >= actualWater && energy.CurrentAmount >= actualEnergy)
            {
                co2.ConsumeAmount(actualCO2);
                water.ConsumeAmount(actualWater);
                energy.ConsumeAmount(actualEnergy);
                resourceManager.RegisterDeviceProduction(DeviceName + GetInstanceID(), ResourceType.Oxygen, oxygenProductionRate);
            }
            else
            {
                resourceManager.UnregisterDeviceProduction(DeviceName + GetInstanceID(), ResourceType.Oxygen);
            }
        }

        protected override void OnDeviceStopped()
        {
            if (resourceManager != null)
            {
                resourceManager.UnregisterDeviceProduction(DeviceName + GetInstanceID(), ResourceType.Oxygen);
            }
            base.OnDeviceStopped();
        }

        protected override void OnDisable()
        {
            OnDeviceStopped();
            base.OnDisable();
        }

        private bool CanOperate()
        {
            return co2.CurrentAmount > 0 && water.CurrentAmount > 0 && energy.CurrentAmount > 0;
        }

        public float GetActualOxygenProduction()
        {
            if (Status != DeviceStatus.Operational || !IsActive) return 0f;
            return OxygenProductionRate * Efficiency;
        }
    }
}
