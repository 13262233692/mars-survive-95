using UnityEngine;
using MarsSurvive.Core;
using MarsSurvive.ResourceSystem;

namespace MarsSurvive.LifeSupport
{
    public class ThermalControl : BaseDevice
    {
        [Header("Temperature Settings")]
        public float TargetTemperature = 22f;
        public float CurrentTemperature = 22f;
        public float MinTemperature = 18f;
        public float MaxTemperature = 26f;
        public float OutsideTemperature = -63f;
        public float HeatLossRate = 0.5f;

        [Header("HVAC Settings")]
        public float HeatingPower = 2f;
        public float CoolingPower = 1.5f;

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
                energy = resourceManager.GetResource(ResourceType.Energy);
            }
        }

        protected override void ProcessDevice(float deltaTime)
        {
            if (energy == null)
            {
                InitializeResources();
                return;
            }

            float heatLoss = (CurrentTemperature - OutsideTemperature) * HeatLossRate * 0.01f * deltaTime;
            CurrentTemperature -= heatLoss;

            float actualEnergy = EnergyConsumption * Efficiency * deltaTime;
            if (energy.CurrentAmount < actualEnergy) return;

            energy.ConsumeAmount(actualEnergy);

            if (CurrentTemperature < TargetTemperature)
            {
                CurrentTemperature += HeatingPower * Efficiency * deltaTime;
            }
            else if (CurrentTemperature > TargetTemperature)
            {
                CurrentTemperature -= CoolingPower * Efficiency * deltaTime;
            }

            CurrentTemperature = Mathf.Clamp(CurrentTemperature, -100f, 50f);
        }

        public bool IsTemperatureSafe()
        {
            return CurrentTemperature >= MinTemperature && CurrentTemperature <= MaxTemperature;
        }

        public float GetTemperatureStatus()
        {
            if (CurrentTemperature < MinTemperature)
                return -1f;
            if (CurrentTemperature > MaxTemperature)
                return 1f;
            return 0f;
        }
    }
}
