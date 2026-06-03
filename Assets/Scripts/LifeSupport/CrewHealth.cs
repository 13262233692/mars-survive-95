using System.Collections.Generic;
using UnityEngine;
using MarsSurvive.Core;
using MarsSurvive.ResourceSystem;

namespace MarsSurvive.LifeSupport
{
    public class CrewMember
    {
        public string Name;
        public float Health = 100f;
        public float MaxHealth = 100f;
        public float Morale = 80f;
        public float Fatigue = 0f;
        public bool IsAlive = true;
        public string Status = "Healthy";
    }

    public class CrewHealth : MonoBehaviour
    {
        public static CrewHealth Instance;

        public List<CrewMember> Crew = new List<CrewMember>();
        public int InitialCrewCount = 4;

        [Header("Health Settings")]
        public float HealthDecayRate = 0.5f;
        public float HealthRecoveryRate = 0.2f;
        public float MoraleDecayRate = 0.1f;
        public float FatigueIncreaseRate = 0.05f;

        private ResourceManager resourceManager;
        private ThermalControl thermalControl;
        private PressureControl pressureControl;

        public event System.Action OnCrewHealthChanged;
        public event System.Action OnCrewDied;

        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
        }

        private void Start()
        {
            resourceManager = ResourceManager.Instance;
            thermalControl = FindObjectOfType<ThermalControl>();
            pressureControl = FindObjectOfType<PressureControl>();
            InitializeCrew();
        }

        private void InitializeCrew()
        {
            string[] names = { "Commander Chen", "Dr. Smith", "Engineer Patel", "Scientist Johnson" };
            for (int i = 0; i < InitialCrewCount; i++)
            {
                Crew.Add(new CrewMember { Name = names[i % names.Length] });
            }
        }

        private void Update()
        {
            UpdateCrewStatus(Time.deltaTime);
        }

        private void UpdateCrewStatus(float deltaTime)
        {
            foreach (var crew in Crew)
            {
                if (!crew.IsAlive) continue;

                bool hasOxygen = !resourceManager.GetResource(ResourceType.Oxygen).IsCritical();
                bool hasWater = !resourceManager.GetResource(ResourceType.Water).IsCritical();
                bool hasFood = !resourceManager.GetResource(ResourceType.Food).IsCritical();
                bool tempSafe = thermalControl != null && thermalControl.IsTemperatureSafe();
                bool pressureSafe = pressureControl != null && pressureControl.IsPressureSafe();

                int unsafeConditions = 0;
                if (!hasOxygen) unsafeConditions += 3;
                if (!hasWater) unsafeConditions += 2;
                if (!hasFood) unsafeConditions += 1;
                if (!tempSafe) unsafeConditions += 1;
                if (!pressureSafe) unsafeConditions += 2;

                if (unsafeConditions > 0)
                {
                    crew.Health -= HealthDecayRate * unsafeConditions * deltaTime;
                    crew.Morale -= MoraleDecayRate * unsafeConditions * deltaTime;
                    crew.Status = GetHealthStatus(crew.Health);
                }
                else
                {
                    crew.Health = Mathf.Min(crew.Health + HealthRecoveryRate * deltaTime, crew.MaxHealth);
                    crew.Morale = Mathf.Min(crew.Morale + MoraleDecayRate * 0.5f * deltaTime, 100f);
                    crew.Status = "Healthy";
                }

                crew.Fatigue += FatigueIncreaseRate * deltaTime;
                crew.Fatigue = Mathf.Clamp(crew.Fatigue, 0f, 100f);

                crew.Health = Mathf.Clamp(crew.Health, 0f, crew.MaxHealth);
                crew.Morale = Mathf.Clamp(crew.Morale, 0f, 100f);

                if (crew.Health <= 0)
                {
                    crew.IsAlive = false;
                    crew.Status = "Deceased";
                    OnCrewDied?.Invoke();
                }
            }

            OnCrewHealthChanged?.Invoke();
            UpdateResourceManagerCrewCount();
        }

        private string GetHealthStatus(float health)
        {
            if (health >= 80f) return "Healthy";
            if (health >= 60f) return "Stable";
            if (health >= 40f) return "Unwell";
            if (health >= 20f) return "Critical";
            return "Dying";
        }

        private void UpdateResourceManagerCrewCount()
        {
            int aliveCount = 0;
            foreach (var crew in Crew)
            {
                if (crew.IsAlive) aliveCount++;
            }
            if (resourceManager != null)
            {
                resourceManager.CrewCount = aliveCount;
            }
        }

        public void RestCrewMember(int index)
        {
            if (index >= 0 && index < Crew.Count && Crew[index].IsAlive)
            {
                Crew[index].Fatigue = Mathf.Max(0, Crew[index].Fatigue - 30f);
            }
        }

        public float GetAverageHealth()
        {
            float total = 0f;
            int alive = 0;
            foreach (var crew in Crew)
            {
                if (crew.IsAlive)
                {
                    total += crew.Health;
                    alive++;
                }
            }
            return alive > 0 ? total / alive : 0f;
        }

        public float GetAverageMorale()
        {
            float total = 0f;
            int alive = 0;
            foreach (var crew in Crew)
            {
                if (crew.IsAlive)
                {
                    total += crew.Morale;
                    alive++;
                }
            }
            return alive > 0 ? total / alive : 0f;
        }

        public int GetAliveCrewCount()
        {
            int count = 0;
            foreach (var crew in Crew)
            {
                if (crew.IsAlive) count++;
            }
            return count;
        }
    }
}
