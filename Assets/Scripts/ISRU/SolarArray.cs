using UnityEngine;
using MarsSurvive.Core;
using MarsSurvive.ResourceSystem;

namespace MarsSurvive.ISRU
{
    public class SolarArray : BaseDevice
    {
        [Header("Solar Settings")]
        public float EnergyProductionRate = 50f;
        public float DustAccumulationRate = 0.1f;
        public float CurrentDustLevel = 0f;
        public float MaxDustLevel = 100f;

        [Header("Day/Night Cycle")]
        public float DayDuration = 88775f;
        private float dayProgress = 0f;

        private Resource energy;

        protected override void Start()
        {
            base.Start();
            InitializeResources();
            DegradationRate = 0.05f;
            EnergyConsumption = 0f;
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

            dayProgress += deltaTime;
            if (dayProgress >= DayDuration) dayProgress = 0f;

            float dayFactor = CalculateDayFactor();
            float dustFactor = 1f - (CurrentDustLevel / MaxDustLevel);
            float energyProductionRate = EnergyProductionRate * Efficiency * dayFactor * dustFactor;

            resourceManager.RegisterDeviceProduction(DeviceName + GetInstanceID(), ResourceType.Energy, energyProductionRate);

            CurrentDustLevel += DustAccumulationRate * deltaTime * 0.01f;
            CurrentDustLevel = Mathf.Clamp(CurrentDustLevel, 0f, MaxDustLevel);
        }

        protected override void OnDeviceStopped()
        {
            if (resourceManager != null)
            {
                resourceManager.UnregisterDeviceProduction(DeviceName + GetInstanceID(), ResourceType.Energy);
            }
            base.OnDeviceStopped();
        }

        protected override void OnDisable()
        {
            OnDeviceStopped();
            base.OnDisable();
        }

        private float CalculateDayFactor()
        {
            float cycle = dayProgress / DayDuration;
            float sunAngle = Mathf.Sin(cycle * Mathf.PI * 2f);
            return Mathf.Clamp01(sunAngle * 1.2f);
        }

        public void CleanPanels()
        {
            CurrentDustLevel = 0f;
        }

        public float GetCurrentOutput()
        {
            if (Status != DeviceStatus.Operational || !IsActive) return 0f;
            float dayFactor = CalculateDayFactor();
            float dustFactor = 1f - (CurrentDustLevel / MaxDustLevel);
            return EnergyProductionRate * Efficiency * dayFactor * dustFactor;
        }
    }
}
