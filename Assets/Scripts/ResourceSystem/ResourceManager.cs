using System.Collections.Generic;
using UnityEngine;
using MarsSurvive.Core;

namespace MarsSurvive.ResourceSystem
{
    public class ResourceManager : MonoBehaviour
    {
        public static ResourceManager Instance;

        public Dictionary<ResourceType, Resource> Resources = new Dictionary<ResourceType, Resource>();

        private Dictionary<ResourceType, Dictionary<string, float>> deviceProductionRates = new Dictionary<ResourceType, Dictionary<string, float>>();

        [Header("Base Capacities")]
        public float OxygenCapacity = 1000f;
        public float WaterCapacity = 500f;
        public float FoodCapacity = 300f;
        public float EnergyCapacity = 2000f;
        public float CO2Capacity = 1000f;
        public float RegolithCapacity = 1000f;
        public float IceCapacity = 500f;
        public float WasteCapacity = 200f;

        [Header("Crew Consumption")]
        public int CrewCount = 4;
        public float OxygenPerPersonPerSecond = 0.025f;
        public float WaterPerPersonPerSecond = 0.015f;
        public float FoodPerPersonPerSecond = 0.008f;
        public float CO2PerPersonPerSecond = 0.02f;

        public event System.Action<ResourceType, float> OnResourceChanged;

        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);

            InitializeResources();
        }

        private void InitializeResources()
        {
            Resources[ResourceType.Oxygen] = new Resource(ResourceType.Oxygen, OxygenCapacity);
            Resources[ResourceType.Water] = new Resource(ResourceType.Water, WaterCapacity);
            Resources[ResourceType.Food] = new Resource(ResourceType.Food, FoodCapacity);
            Resources[ResourceType.Energy] = new Resource(ResourceType.Energy, EnergyCapacity);
            Resources[ResourceType.CarbonDioxide] = new Resource(ResourceType.CarbonDioxide, CO2Capacity);
            Resources[ResourceType.Regolith] = new Resource(ResourceType.Regolith, RegolithCapacity);
            Resources[ResourceType.Ice] = new Resource(ResourceType.Ice, IceCapacity);
            Resources[ResourceType.Waste] = new Resource(ResourceType.Waste, WasteCapacity);

            foreach (ResourceType type in System.Enum.GetValues(typeof(ResourceType)))
            {
                deviceProductionRates[type] = new Dictionary<string, float>();
            }
        }

        private void Update()
        {
            UpdateCrewConsumption();
            UpdateTotalProductionRates();
            UpdateAllResources();
        }

        private void UpdateCrewConsumption()
        {
            float totalOxygen = OxygenPerPersonPerSecond * CrewCount;
            float totalWater = WaterPerPersonPerSecond * CrewCount;
            float totalFood = FoodPerPersonPerSecond * CrewCount;

            Resources[ResourceType.Oxygen].ConsumptionRate = totalOxygen;
            Resources[ResourceType.Water].ConsumptionRate = totalWater;
            Resources[ResourceType.Food].ConsumptionRate = totalFood;
        }

        private void UpdateTotalProductionRates()
        {
            foreach (var kvp in deviceProductionRates)
            {
                ResourceType type = kvp.Key;
                float totalProduction = 0f;

                foreach (var deviceRate in kvp.Value.Values)
                {
                    totalProduction += deviceRate;
                }

                if (type == ResourceType.CarbonDioxide)
                {
                    totalProduction += CO2PerPersonPerSecond * CrewCount;
                }

                Resources[type].ProductionRate = totalProduction;
            }
        }

        private void UpdateAllResources()
        {
            foreach (var resource in Resources.Values)
            {
                resource.UpdateResource(Time.deltaTime);
                OnResourceChanged?.Invoke(resource.Type, resource.GetPercentage());
            }
        }

        public void RegisterDeviceProduction(string deviceId, ResourceType resourceType, float productionRate)
        {
            if (!deviceProductionRates.ContainsKey(resourceType))
            {
                deviceProductionRates[resourceType] = new Dictionary<string, float>();
            }
            deviceProductionRates[resourceType][deviceId] = productionRate;
        }

        public void UnregisterDeviceProduction(string deviceId, ResourceType resourceType)
        {
            if (deviceProductionRates.ContainsKey(resourceType))
            {
                deviceProductionRates[resourceType].Remove(deviceId);
            }
        }

        public Resource GetResource(ResourceType type)
        {
            Resources.TryGetValue(type, out var resource);
            return resource;
        }

        public float GetResourceAmount(ResourceType type)
        {
            return Resources.TryGetValue(type, out var resource) ? resource.CurrentAmount : 0f;
        }

        public bool ConsumeResource(ResourceType type, float amount)
        {
            if (Resources.TryGetValue(type, out var resource))
            {
                return resource.ConsumeAmount(amount);
            }
            return false;
        }

        public void AddResource(ResourceType type, float amount)
        {
            if (Resources.TryGetValue(type, out var resource))
            {
                resource.AddAmount(amount);
            }
        }

        public void SetResourceProduction(ResourceType type, float rate)
        {
            if (Resources.TryGetValue(type, out var resource))
            {
                resource.ProductionRate = rate;
            }
        }

        public bool HasCriticalResource()
        {
            return Resources[ResourceType.Oxygen].IsCritical() ||
                   Resources[ResourceType.Water].IsCritical() ||
                   Resources[ResourceType.Food].IsCritical();
        }
    }
}
