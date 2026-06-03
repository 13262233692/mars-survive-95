using UnityEngine;
using MarsSurvive.Core;
using MarsSurvive.ResourceSystem;

namespace MarsSurvive.ISRU
{
    public class MOXIE : BaseDevice
    {
        [Header("MOXIE Settings (Mars Oxygen In-Situ Resource Utilization Experiment)")]
        public float CO2ConsumptionRate = 0.1f;
        public float OxygenProductionRate = 0.02f;
        public float OperatingTemperature = 800f;

        private Resource co2;
        private Resource oxygen;
        private Resource energy;

        [Header("Warm-up")]
        public float WarmUpTime = 30f;
        private float currentWarmUp = 0f;
        private bool isWarmedUp = false;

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
                oxygen = resourceManager.GetResource(ResourceType.Oxygen);
                energy = resourceManager.GetResource(ResourceType.Energy);
            }
        }

        protected override void ProcessDevice(float deltaTime)
        {
            if (co2 == null || oxygen == null || energy == null)
            {
                InitializeResources();
                return;
            }

            if (!isWarmedUp)
            {
                WarmUp(deltaTime);
                resourceManager.UnregisterDeviceProduction(DeviceName + GetInstanceID(), ResourceType.Oxygen);
                return;
            }

            float actualEnergy = EnergyConsumption * Efficiency * deltaTime;
            float co2Input = CO2ConsumptionRate * Efficiency * deltaTime;
            float oxygenProductionRate = OxygenProductionRate * Efficiency;

            if (energy.CurrentAmount >= actualEnergy && co2.CurrentAmount >= co2Input)
            {
                co2.ConsumeAmount(co2Input);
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

        private void WarmUp(float deltaTime)
        {
            float warmUpEnergy = EnergyConsumption * 2f * deltaTime;
            if (energy.CurrentAmount >= warmUpEnergy)
            {
                energy.ConsumeAmount(warmUpEnergy);
                currentWarmUp += deltaTime;
                if (currentWarmUp >= WarmUpTime)
                {
                    isWarmedUp = true;
                }
            }
        }

        public float GetWarmUpPercentage()
        {
            return currentWarmUp / WarmUpTime;
        }

        public override void ToggleDevice()
        {
            base.ToggleDevice();
            if (!IsActive)
            {
                isWarmedUp = false;
                currentWarmUp = 0f;
            }
        }
    }
}
