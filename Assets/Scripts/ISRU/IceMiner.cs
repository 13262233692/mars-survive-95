using UnityEngine;
using MarsSurvive.Core;
using MarsSurvive.ResourceSystem;

namespace MarsSurvive.ISRU
{
    public class IceMiner : BaseDevice
    {
        [Header("Ice Mining Settings")]
        public float IceExtractionRate = 0.08f;
        public float RegolithExtractionRate = 0.02f;
        public float DrillingDepth = 0f;
        public float MaxDrillingDepth = 100f;

        [Header("Ice Deposit")]
        public float TotalIceDeposit = 5000f;
        public float RemainingIce;

        private Resource ice;
        private Resource regolith;
        private Resource energy;

        protected override void Start()
        {
            base.Start();
            InitializeResources();
            RemainingIce = TotalIceDeposit;
        }

        private void InitializeResources()
        {
            if (resourceManager != null)
            {
                ice = resourceManager.GetResource(ResourceType.Ice);
                regolith = resourceManager.GetResource(ResourceType.Regolith);
                energy = resourceManager.GetResource(ResourceType.Energy);
            }
        }

        protected override void ProcessDevice(float deltaTime)
        {
            if (ice == null || regolith == null || energy == null)
            {
                InitializeResources();
                return;
            }

            if (RemainingIce <= 0)
            {
                SetFailed();
                resourceManager.UnregisterDeviceProduction(DeviceName + GetInstanceID(), ResourceType.Ice);
                resourceManager.UnregisterDeviceProduction(DeviceName + GetInstanceID(), ResourceType.Regolith);
                return;
            }

            float actualEnergy = EnergyConsumption * Efficiency * deltaTime;
            float iceProductionRate = IceExtractionRate * Efficiency;
            float regolithProductionRate = RegolithExtractionRate * Efficiency;

            if (energy.CurrentAmount >= actualEnergy)
            {
                float iceThisFrame = iceProductionRate * deltaTime;
                iceThisFrame = Mathf.Min(iceThisFrame, RemainingIce);
                RemainingIce -= iceThisFrame;

                energy.ConsumeAmount(actualEnergy);
                resourceManager.RegisterDeviceProduction(DeviceName + GetInstanceID(), ResourceType.Ice, iceProductionRate);
                resourceManager.RegisterDeviceProduction(DeviceName + GetInstanceID() + "_reg", ResourceType.Regolith, regolithProductionRate);

                DrillingDepth += deltaTime * 0.01f * Efficiency;
            }
            else
            {
                resourceManager.UnregisterDeviceProduction(DeviceName + GetInstanceID(), ResourceType.Ice);
                resourceManager.UnregisterDeviceProduction(DeviceName + GetInstanceID() + "_reg", ResourceType.Regolith);
            }
        }

        protected override void OnDisable()
        {
            if (resourceManager != null)
            {
                resourceManager.UnregisterDeviceProduction(DeviceName + GetInstanceID(), ResourceType.Ice);
                resourceManager.UnregisterDeviceProduction(DeviceName + GetInstanceID() + "_reg", ResourceType.Regolith);
            }
            base.OnDisable();
        }

        public float GetIceRemainingPercentage()
        {
            return RemainingIce / TotalIceDeposit;
        }

        public void RelocateMiner()
        {
            DrillingDepth = 0f;
            RemainingIce = TotalIceDeposit;
            Repair();
        }
    }
}
