using UnityEngine;

namespace MarsSurvive.Core
{
    public abstract class BaseDevice : MonoBehaviour
    {
        public string DeviceName;
        public DeviceStatus Status = DeviceStatus.Operational;
        public float Efficiency = 1f;
        public float Durability = 100f;
        public float MaxDurability = 100f;
        public float DegradationRate = 0.5f;
        public float EnergyConsumption = 10f;
        public bool IsActive = true;

        protected ResourceManager resourceManager;

        protected virtual void Start()
        {
            resourceManager = FindObjectOfType<ResourceManager>();
        }

        protected virtual void Update()
        {
            if (IsActive && Status == DeviceStatus.Operational)
            {
                ProcessDevice(Time.deltaTime);
                Degrade(Time.deltaTime);
            }
        }

        protected abstract void ProcessDevice(float deltaTime);

        protected virtual void Degrade(float deltaTime)
        {
            Durability -= DegradationRate * deltaTime * Efficiency;
            if (Durability <= 0)
            {
                Durability = 0;
                SetFailed();
            }
            else if (Durability < 30f)
            {
                Status = DeviceStatus.Degraded;
                Efficiency = 0.5f;
            }
            else if (Durability < 50f)
            {
                Efficiency = 0.8f;
            }
        }

        public virtual void Repair()
        {
            Durability = MaxDurability;
            Status = DeviceStatus.Operational;
            Efficiency = 1f;
        }

        public virtual void SetFailed()
        {
            Status = DeviceStatus.Failed;
            IsActive = false;
            OnDeviceStopped();
        }

        public virtual void ToggleDevice()
        {
            if (Status == DeviceStatus.Failed) return;
            IsActive = !IsActive;
            if (!IsActive)
            {
                OnDeviceStopped();
            }
        }

        protected virtual void OnDeviceStopped()
        {
        }

        public float GetDurabilityPercentage()
        {
            return Durability / MaxDurability;
        }

        protected virtual void OnDisable()
        {
        }
    }
}
