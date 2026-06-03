using UnityEngine;
using MarsSurvive.Core;
using MarsSurvive.ResourceSystem;

namespace MarsSurvive.LifeSupport
{
    public class PressureControl : BaseDevice
    {
        [Header("Pressure Settings")]
        public float TargetPressure = 101.3f;
        public float CurrentPressure = 101.3f;
        public float MinPressure = 95f;
        public float MaxPressure = 108f;
        public float LeakRate = 0.02f;

        [Header("Pump Settings")]
        public float PressurizationRate = 0.5f;
        public float OxygenPressureRatio = 0.21f;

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
                oxygen = resourceManager.GetResource(ResourceType.Oxygen);
                energy = resourceManager.GetResource(ResourceType.Energy);
            }
        }

        protected override void ProcessDevice(float deltaTime)
        {
            if (oxygen == null || energy == null)
            {
                InitializeResources();
                return;
            }

            CurrentPressure -= LeakRate * deltaTime;

            float actualEnergy = EnergyConsumption * Efficiency * deltaTime;
            if (energy.CurrentAmount < actualEnergy) return;

            if (CurrentPressure < TargetPressure)
            {
                float pressureNeeded = TargetPressure - CurrentPressure;
                float oxygenNeeded = pressureNeeded * OxygenPressureRatio * 0.1f;

                if (oxygen.CurrentAmount >= oxygenNeeded * deltaTime)
                {
                    oxygen.ConsumeAmount(oxygenNeeded * deltaTime);
                    CurrentPressure += PressurizationRate * Efficiency * deltaTime;
                    energy.ConsumeAmount(actualEnergy);
                }
            }

            CurrentPressure = Mathf.Clamp(CurrentPressure, 0f, 200f);
        }

        public bool IsPressureSafe()
        {
            return CurrentPressure >= MinPressure && CurrentPressure <= MaxPressure;
        }

        public float GetPressureStatus()
        {
            if (CurrentPressure < MinPressure)
                return -1f;
            if (CurrentPressure > MaxPressure)
                return 1f;
            return 0f;
        }

        public void SealLeak()
        {
            LeakRate = 0.02f;
        }
    }
}
