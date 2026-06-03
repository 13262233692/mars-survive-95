using System.Collections.Generic;
using UnityEngine;
using MarsSurvive.Core;
using MarsSurvive.ResourceSystem;
using MarsSurvive.Events;
using MarsSurvive.LifeSupport;

namespace MarsSurvive.EVA
{
    public class EvaMissionManager : MonoBehaviour
    {
        public static EvaMissionManager Instance;

        [Header("Rovers")]
        public List<MarsRover> Rovers = new List<MarsRover>();
        public int MaxRovers = 2;

        [Header("Risk Settings")]
        [Range(0, 1)] public float BaseRiskPerKm = 0.02f;
        [Range(0, 1)] public float DustStormRiskMultiplier = 3f;
        [Range(0, 1)] public float MechanicalFailureChance = 0.005f;
        [Range(0, 1)] public float GettingLostChance = 0.002f;

        [Header("Mission Templates")]
        public List<MissionTemplate> MissionTemplates = new List<MissionTemplate>();

        [Header("Mission History")]
        public List<MissionRecord> MissionHistory = new List<MissionRecord>();

        [Header("Rewards")]
        public float RockSampleResearchValue = 10f;

        private ResourceManager resourceManager;
        private EventManager eventManager;
        private CrewHealth crewHealth;

        public event System.Action<MarsRover> OnMissionStarted;
        public event System.Action<MarsRover, bool> OnMissionEnded;
        public event System.Action<string, float, float, float> OnResourcesCollected;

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
            eventManager = EventManager.Instance;
            crewHealth = CrewHealth.Instance;

            InitializeRovers();
            InitializeMissionTemplates();
        }

        private void InitializeRovers()
        {
            var roverObj1 = new GameObject("Rover_Perseverance");
            roverObj1.transform.parent = transform;
            var rover1 = roverObj1.AddComponent<MarsRover>();
            rover1.RoverName = "Perseverance";
            rover1.Type = RoverType.Exploration;
            Rovers.Add(rover1);

            var roverObj2 = new GameObject("Rover_Curiosity");
            roverObj2.transform.parent = transform;
            var rover2 = roverObj2.AddComponent<MarsRover>();
            rover2.RoverName = "Curiosity";
            rover2.Type = RoverType.Science;
            rover2.CargoCapacity = 80f;
            Rovers.Add(rover2);

            foreach (var rover in Rovers)
            {
                rover.OnMissionComplete += () => OnRoverMissionComplete(rover);
                rover.OnMissionFailed += () => OnRoverMissionFailed(rover);
            }
        }

        private void InitializeMissionTemplates()
        {
            MissionTemplates.Add(new MissionTemplate
            {
                Type = MissionType.IceProspecting,
                Name = "Ice Prospecting",
                Description = "Search for subsurface ice deposits",
                BaseDistance = 3f,
                Duration = 30f,
                IceBonus = 1.5f,
                RiskMultiplier = 1f
            });

            MissionTemplates.Add(new MissionTemplate
            {
                Type = MissionType.RockSampling,
                Name = "Rock Sampling",
                Description = "Collect geological samples",
                BaseDistance = 5f,
                Duration = 45f,
                RockBonus = 2f,
                RiskMultiplier = 1.2f
            });

            MissionTemplates.Add(new MissionTemplate
            {
                Type = MissionType.ScienceExperiment,
                Name = "Science Experiment",
                Description = "Deploy scientific instruments",
                BaseDistance = 4f,
                Duration = 60f,
                RegolithBonus = 1.3f,
                RockBonus = 1.5f,
                RiskMultiplier = 1.5f
            });

            MissionTemplates.Add(new MissionTemplate
            {
                Type = MissionType.Scouting,
                Name = "Scouting Mission",
                Description = "Explore surrounding terrain",
                BaseDistance = 8f,
                Duration = 40f,
                RiskMultiplier = 2f
            });
        }

        private void Update()
        {
            foreach (var rover in Rovers)
            {
                rover.UpdateRover(Time.deltaTime);

                if (rover.Status != RoverStatus.Docked && rover.Status != RoverStatus.BrokenDown)
                {
                    CheckMissionRisks(rover);
                }
            }
        }

        public bool StartMission(int roverIndex, MissionType missionType, float customDistance = -1)
        {
            if (roverIndex < 0 || roverIndex >= Rovers.Count) return false;

            var rover = Rovers[roverIndex];
            if (rover.Status != RoverStatus.Docked) return false;
            if (rover.GetBatteryPercentage() < 0.2f) return false;

            var template = MissionTemplates.Find(t => t.Type == missionType);
            if (template == null) return false;

            float distance = customDistance > 0 ? Mathf.Min(customDistance, rover.MaxRange) : template.BaseDistance;

            rover.CrewOnBoard = Mathf.Min(1, crewHealth.GetAliveCrewCount());

            rover.StartMission(distance);
            OnMissionStarted?.Invoke(rover);

            LogEvent($"[EVA] {rover.RoverName} started {template.Name} mission at {distance:F1} km");

            return true;
        }

        private void CheckMissionRisks(MarsRover rover)
        {
            float dustStormActive = eventManager != null && eventManager.HasActiveEventOfType(EventType.DustStorm) ? DustStormRiskMultiplier : 1f;

            float roll = Random.value;
            float distanceFactor = 1f + (rover.DistanceFromBase * BaseRiskPerKm);

            float failureChance = MechanicalFailureChance * distanceFactor * dustStormActive;
            if (roll < failureChance)
            {
                rover.BreakDown("Mechanical failure");
                LogEvent($"[EVA] {rover.RoverName} suffered mechanical failure at {rover.DistanceFromBase:F1} km");
                return;
            }

            roll = Random.value;
            float lostChance = GettingLostChance * distanceFactor;
            if (roll < lostChance)
            {
                rover.TravelSpeed *= 0.5f;
                LogEvent($"[EVA] {rover.RoverName} is having navigation difficulties");
            }
        }

        private void OnRoverMissionComplete(MarsRover rover)
        {
            var cargo = rover.UnloadCargo();

            float ice = cargo.ice;
            float regolith = cargo.regolith;
            float rocks = cargo.rocks;

            if (resourceManager != null)
            {
                resourceManager.AddResource(ResourceType.Ice, ice);
                resourceManager.AddResource(ResourceType.Regolith, regolith);
            }

            rover.RechargeBattery();

            MissionHistory.Add(new MissionRecord
            {
                RoverName = rover.RoverName,
                CompletionTime = Time.time,
                IceCollected = ice,
                RegolithCollected = regolith,
                RockSamples = rocks,
                Success = true
            });

            OnMissionEnded?.Invoke(rover, true);
            OnResourcesCollected?.Invoke(rover.RoverName, ice, regolith, rocks);
            LogEvent($"[EVA] {rover.RoverName} returned! Collected: Ice={ice:F1}, Regolith={regolith:F1}, Rocks={rocks:F1}");
        }

        private void OnRoverMissionFailed(MarsRover rover)
        {
            if (crewHealth != null && rover.CrewOnBoard > 0)
            {
                foreach (var crew in crewHealth.Crew)
                {
                    if (crew.IsAlive)
                    {
                        crew.Health -= 15f;
                        crew.Morale -= 10f;
                        break;
                    }
                }
            }

            MissionHistory.Add(new MissionRecord
            {
                RoverName = rover.RoverName,
                CompletionTime = Time.time,
                Success = false
            });

            OnMissionEnded?.Invoke(rover, false);
            LogEvent($"[EVA] ALERT: {rover.RoverName} mission failed!");
        }

        public void RepairRover(int roverIndex)
        {
            if (roverIndex < 0 || roverIndex >= Rovers.Count) return;
            Rovers[roverIndex].RepairRover();
            LogEvent($"[EVA] {Rovers[roverIndex].RoverName} repaired remotely");
        }

        public void RecallRover(int roverIndex)
        {
            if (roverIndex < 0 || roverIndex >= Rovers.Count) return;
            Rovers[roverIndex].EmergencyRecall();
            LogEvent($"[EVA] {Rovers[roverIndex].RoverName} recalled to base");
        }

        private void LogEvent(string message)
        {
            if (eventManager != null)
            {
                eventManager.LogEvent(message);
            }
            else
            {
                Debug.Log(message);
            }
        }

        public MarsRover GetRover(int index)
        {
            return index >= 0 && index < Rovers.Count ? Rovers[index] : null;
        }

        public int GetAvailableRoverCount()
        {
            int count = 0;
            foreach (var rover in Rovers)
            {
                if (rover.Status == RoverStatus.Docked && rover.GetBatteryPercentage() >= 0.2f)
                    count++;
            }
            return count;
        }
    }

    [System.Serializable]
    public class MissionTemplate
    {
        public MissionType Type;
        public string Name;
        public string Description;
        public float BaseDistance;
        public float Duration;
        public float IceBonus = 1f;
        public float RegolithBonus = 1f;
        public float RockBonus = 1f;
        public float RiskMultiplier = 1f;
    }

    [System.Serializable]
    public class MissionRecord
    {
        public string RoverName;
        public float CompletionTime;
        public float IceCollected;
        public float RegolithCollected;
        public float RockSamples;
        public bool Success;
    }
}
