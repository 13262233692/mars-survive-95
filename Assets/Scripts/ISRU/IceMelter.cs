using UnityEngine;
using MarsSurvive.Core;
using MarsSurvive.ResourceSystem;

namespace MarsSurvive.ISRU
{
    public class IceMelter : BaseDevice
    {
        [Header("Ice Melting Settings")]
        public float IceConsumptionRate = 0.1f;
        public float WaterProductionRate = 0.09f;
        public float MeltingTemperature = 273f;

        private Resource ice;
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
                ice = resourceManager.GetResource(ResourceType.Ice);
                water = resourceManager.GetResource(ResourceType.Water);
                energy = resourceManager.GetResource(ResourceType.Energy);
            }
        }

        protected override void ProcessDevice(float deltaTime)
        {
            if (ice == null || water == null || energy == null)
            {
                InitializeResources();
                return;
            }

            float actualEnergy = EnergyConsumption * Efficiency * deltaTime;
            float iceInput = IceConsumptionRate * Efficiency * deltaTime;
            float waterProductionRate = WaterProductionRate * Efficiency;

            if (energy.CurrentAmount >= actualEnergy && ice.CurrentAmount >= iceInput)
            {
                ice.ConsumeAmount(iceInput);
                energy.ConsumeAmount(actualEnergy);
                resourceManager.RegisterDeviceProduction(DeviceName + GetInstanceID(), ResourceType.Water, waterProductionRate);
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
    }
}
