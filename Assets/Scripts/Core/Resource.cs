using UnityEngine;

namespace MarsSurvive.Core
{
    [System.Serializable]
    public class Resource
    {
        public ResourceType Type;
        public float CurrentAmount;
        public float MaxCapacity;
        public float ConsumptionRate;
        public float ProductionRate;

        public Resource(ResourceType type, float maxCapacity, float consumptionRate = 0f)
        {
            Type = type;
            MaxCapacity = maxCapacity;
            CurrentAmount = maxCapacity * 0.8f;
            ConsumptionRate = consumptionRate;
            ProductionRate = 0f;
        }

        public void UpdateResource(float deltaTime)
        {
            float netChange = (ProductionRate - ConsumptionRate) * deltaTime;
            CurrentAmount = Mathf.Clamp(CurrentAmount + netChange, 0f, MaxCapacity);
        }

        public void AddAmount(float amount)
        {
            CurrentAmount = Mathf.Clamp(CurrentAmount + amount, 0f, MaxCapacity);
        }

        public bool ConsumeAmount(float amount)
        {
            if (CurrentAmount >= amount)
            {
                CurrentAmount -= amount;
                return true;
            }
            return false;
        }

        public float GetPercentage()
        {
            return CurrentAmount / MaxCapacity;
        }

        public bool IsLow()
        {
            return GetPercentage() < 0.2f;
        }

        public bool IsCritical()
        {
            return GetPercentage() < 0.1f;
        }
    }
}
