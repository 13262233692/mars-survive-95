using UnityEngine;
using MarsSurvive.Core;
using MarsSurvive.ResourceSystem;

namespace MarsSurvive.LifeSupport
{
    public class WasteManagement : BaseDevice
    {
        [Header("Waste Processing")]
        public float WasteProcessingRate = 0.05f;
        public float WaterRecoveryRate = 0.6f;
        public float RecycledMaterialRate = 0.02f;

        [Header("Waste Accumulation")]
        public float BaseWastePerPerson = 0.01f;

        private Resource waste;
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
                waste = resourceManager.GetResource(ResourceType.Waste);
                water = resourceManager.GetResource(ResourceType.Water);
                energy = resourceManager.GetResource(ResourceType.Energy);
            }
        }

        protected override void ProcessDevice(float deltaTime)
        {
            if (waste == null || water == null || energy == null)
            {
                InitializeResources();
                return;
            }

            float actualEnergy = EnergyConsumption * Efficiency * deltaTime;
            float wasteToProcess = WasteProcessingRate * Efficiency * deltaTime;
            float waterProductionRate = WasteProcessingRate * Efficiency * WaterRecoveryRate;

            if (energy.CurrentAmount >= actualEnergy && waste.CurrentAmount >= wasteToProcess)
            {
                waste.ConsumeAmount(wasteToProcess);
                energy.ConsumeAmount(actualEnergy);
                resourceManager.RegisterDeviceProduction(DeviceName + GetInstanceID(), ResourceType.Water, waterProductionRate);
            }
            else
            {
                resourceManager.UnregisterDeviceProduction(DeviceName + GetInstanceID(), ResourceType.Water);
            }
        }

        protected override void OnDisable()
        {
            if (resourceManager != null)
            {
                resourceManager.UnregisterDeviceProduction(DeviceName + GetInstanceID(), ResourceType.Water);
            }
            base.OnDisable();
        }

        public float GetProcessingEfficiency()
        {
            if (Status != DeviceStatus.Operational || !IsActive) return 0f;
            return Efficiency * WaterRecoveryRate;
        }
    }
}
