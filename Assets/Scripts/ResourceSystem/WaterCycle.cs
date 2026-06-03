using UnityEngine;
using MarsSurvive.Core;

namespace MarsSurvive.ResourceSystem
{
    public class WaterCycle : BaseDevice
    {
        [Header("Water Recovery Settings")]
        public float RecoveryEfficiency = 0.85f;
        public float WasteWaterInputRate = 0.04f;
        public float CleanWaterOutputRate = 0.035f;

        private Resource water;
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
                water = resourceManager.GetResource(ResourceType.Water);
                waste = resourceManager.GetResource(ResourceType.Waste);
                energy = resourceManager.GetResource(ResourceType.Energy);
            }
        }

        protected override void ProcessDevice(float deltaTime)
        {
            if (water == null || waste == null || energy == null)
            {
                InitializeResources();
                return;
            }

            float actualEnergy = EnergyConsumption * Efficiency * deltaTime;
            float wasteInput = WasteWaterInputRate * Efficiency * deltaTime;
            float waterOutputRate = CleanWaterOutputRate * Efficiency * RecoveryEfficiency;

            if (energy.CurrentAmount >= actualEnergy && waste.CurrentAmount >= wasteInput)
            {
                waste.ConsumeAmount(wasteInput);
                energy.ConsumeAmount(actualEnergy);
                resourceManager.RegisterDeviceProduction(DeviceName + GetInstanceID(), ResourceType.Water, waterOutputRate);
            }
            else
            {
                resourceManager.UnregisterDeviceProduction(DeviceName + GetInstanceID(), ResourceType.Water);
            }
        }

        protected override void OnDeviceStopped()
        {
            if (resourceManager != null)
            {
                resourceManager.UnregisterDeviceProduction(DeviceName + GetInstanceID(), ResourceType.Water);
            }
            base.OnDeviceStopped();
        }

        protected override void OnDisable()
        {
            OnDeviceStopped();
            base.OnDisable();
        }

        public float GetNetWaterProduction()
        {
            if (Status != DeviceStatus.Operational || !IsActive) return 0f;
            return CleanWaterOutputRate * Efficiency * RecoveryEfficiency;
        }
    }
}
