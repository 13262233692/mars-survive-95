using System.Collections.Generic;
using UnityEngine;
using MarsSurvive.Core;
using MarsSurvive.ISRU;
using MarsSurvive.LifeSupport;
using MarsSurvive.ResourceSystem;

namespace MarsSurvive.Events
{
    public class EventManager : MonoBehaviour
    {
        public static EventManager Instance;

        public List<GameEvent> ActiveEvents = new List<GameEvent>();
        public List<GameEvent> EventHistory = new List<GameEvent>();

        [Header("Event Settings")]
        public float BaseEventInterval = 60f;
        public float EventIntervalVariance = 30f;
        public float NextEventTime;

        [Header("Event Probabilities")]
        [Range(0, 1)] public float DustStormChance = 0.25f;
        [Range(0, 1)] public float EquipmentFailureChance = 0.2f;
        [Range(0, 1)] public float SolarFlareChance = 0.1f;
        [Range(0, 1)] public float MicroMeteoriteChance = 0.1f;
        [Range(0, 1)] public float PressureLeakChance = 0.1f;
        [Range(0, 1)] public float PositiveEventChance = 0.25f;

        public event System.Action<GameEvent> OnEventStarted;
        public event System.Action<GameEvent> OnEventEnded;
        public event System.Action<string> OnEventLog;

        private ResourceManager resourceManager;
        private List<BaseDevice> allDevices;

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
            ScheduleNextEvent();
        }

        private void Update()
        {
            UpdateActiveEvents(Time.deltaTime);

            if (Time.time >= NextEventTime)
            {
                TriggerRandomEvent();
                ScheduleNextEvent();
            }
        }

        private void ScheduleNextEvent()
        {
            NextEventTime = Time.time + BaseEventInterval + Random.Range(-EventIntervalVariance, EventIntervalVariance);
        }

        private void UpdateActiveEvents(float deltaTime)
        {
            for (int i = ActiveEvents.Count - 1; i >= 0; i--)
            {
                ActiveEvents[i].Update(deltaTime);
                if (!ActiveEvents[i].IsActive)
                {
                    ActiveEvents.RemoveAt(i);
                }
            }
        }

        public void TriggerRandomEvent()
        {
            float roll = Random.value;
            float cumulative = 0f;

            cumulative += DustStormChance;
            if (roll < cumulative)
            {
                TriggerDustStorm();
                return;
            }

            cumulative += EquipmentFailureChance;
            if (roll < cumulative)
            {
                TriggerEquipmentFailure();
                return;
            }

            cumulative += SolarFlareChance;
            if (roll < cumulative)
            {
                TriggerSolarFlare();
                return;
            }

            cumulative += MicroMeteoriteChance;
            if (roll < cumulative)
            {
                TriggerMicroMeteorite();
                return;
            }

            cumulative += PressureLeakChance;
            if (roll < cumulative)
            {
                TriggerPressureLeak();
                return;
            }

            TriggerPositiveEvent();
        }

        private void TriggerDustStorm()
        {
            var severity = GetRandomSeverity();
            float duration = GetDurationBySeverity(severity);

            var evt = new GameEvent(
                EventType.DustStorm,
                severity,
                "Dust Storm Approaching",
                $"A {severity.ToString().ToLower()} dust storm is affecting the base. Solar panel efficiency will be reduced.",
                duration
            );

            evt.OnStart = () =>
            {
                var solarArrays = FindObjectsOfType<SolarArray>();
                foreach (var solar in solarArrays)
                {
                    float dustAmount = severity == EventSeverity.Critical ? 50f :
                                      severity == EventSeverity.Severe ? 30f :
                                      severity == EventSeverity.Moderate ? 15f : 5f;
                    solar.CurrentDustLevel += dustAmount;
                }
                LogEvent($"Dust storm started! Severity: {severity}");
            };

            evt.OnEnd = () =>
            {
                LogEvent("Dust storm has passed.");
            };

            StartEvent(evt);
        }

        private void TriggerEquipmentFailure()
        {
            allDevices = new List<BaseDevice>(FindObjectsOfType<BaseDevice>());
            if (allDevices.Count == 0) return;

            var device = allDevices[Random.Range(0, allDevices.Count)];
            var severity = GetRandomSeverity();

            var evt = new GameEvent(
                EventType.EquipmentFailure,
                severity,
                $"Equipment Failure: {device.DeviceName}",
                $"{device.DeviceName} has malfunctioned and requires maintenance.",
                GetDurationBySeverity(severity)
            );

            evt.OnStart = () =>
            {
                float damage = severity == EventSeverity.Critical ? 80f :
                              severity == EventSeverity.Severe ? 50f :
                              severity == EventSeverity.Moderate ? 30f : 15f;
                device.Durability = Mathf.Max(0, device.Durability - damage);
                if (device.Durability <= 0)
                {
                    device.SetFailed();
                }
                LogEvent($"{device.DeviceName} failure! Durability reduced by {damage}%");
            };

            StartEvent(evt);
        }

        private void TriggerSolarFlare()
        {
            var severity = GetRandomSeverity();

            var evt = new GameEvent(
                EventType.SolarFlare,
                severity,
                "Solar Flare Detected",
                "A solar flare is causing radiation levels to rise. Crew health may be affected.",
                GetDurationBySeverity(severity)
            );

            evt.OnStart = () =>
            {
                float healthDamage = severity == EventSeverity.Critical ? 20f :
                                    severity == EventSeverity.Severe ? 10f :
                                    severity == EventSeverity.Moderate ? 5f : 2f;

                var crewHealth = FindObjectOfType<CrewHealth>();
                if (crewHealth != null)
                {
                    foreach (var crew in crewHealth.Crew)
                    {
                        if (crew.IsAlive)
                        {
                            crew.Health = Mathf.Max(0, crew.Health - healthDamage);
                        }
                    }
                }
                LogEvent($"Solar flare! Crew taking {healthDamage} radiation damage.");
            };

            StartEvent(evt);
        }

        private void TriggerMicroMeteorite()
        {
            var severity = GetRandomSeverity();

            var evt = new GameEvent(
                EventType.MicroMeteorite,
                severity,
                "Micro-Meteorite Strike",
                "Micro-meteorites have impacted the base structure.",
                GetDurationBySeverity(severity)
            );

            evt.OnStart = () =>
            {
                var pressure = FindObjectOfType<PressureControl>();
                if (pressure != null)
                {
                    float leakIncrease = severity == EventSeverity.Critical ? 0.5f :
                                        severity == EventSeverity.Severe ? 0.3f :
                                        severity == EventSeverity.Moderate ? 0.15f : 0.05f;
                    pressure.LeakRate += leakIncrease;
                }
                LogEvent("Micro-meteorite strike! Pressure leak rate increased.");
            };

            StartEvent(evt);
        }

        private void TriggerPressureLeak()
        {
            var severity = GetRandomSeverity();

            var evt = new GameEvent(
                EventType.PressureLeak,
                severity,
                "Hull Pressure Leak",
                "A leak has been detected in the habitat module.",
                GetDurationBySeverity(severity)
            );

            evt.OnStart = () =>
            {
                var pressure = FindObjectOfType<PressureControl>();
                if (pressure != null)
                {
                    float leakIncrease = severity == EventSeverity.Critical ? 0.8f :
                                        severity == EventSeverity.Severe ? 0.4f :
                                        severity == EventSeverity.Moderate ? 0.2f : 0.1f;
                    pressure.LeakRate += leakIncrease;
                }
                LogEvent($"Hull breach! Severe pressure leak detected.");
            };

            StartEvent(evt);
        }

        private void TriggerPositiveEvent()
        {
            int positiveType = Random.Range(0, 3);

            switch (positiveType)
            {
                case 0:
                    TriggerIceDepositFound();
                    break;
                case 1:
                    TriggerCleaningEvent();
                    break;
                case 2:
                    TriggerSystemReboot();
                    break;
            }
        }

        private void TriggerIceDepositFound()
        {
            var evt = new GameEvent(
                EventType.IceDepositFound,
                EventSeverity.Minor,
                "Ice Deposit Discovered!",
                "Sensors have detected a nearby ice deposit. Ice reserves have been replenished.",
                5f
            );

            evt.OnStart = () =>
            {
                resourceManager.AddResource(ResourceType.Ice, 200f);
                LogEvent("Ice deposit discovered! +200 Ice");
            };

            StartEvent(evt);
        }

        private void TriggerCleaningEvent()
        {
            var evt = new GameEvent(
                EventType.SolarPanelCleaningRain,
                EventSeverity.Minor,
                "Dust Devils Clean Panels",
                "Unusual wind patterns have cleaned dust off the solar panels!",
                5f
            );

            evt.OnStart = () =>
            {
                var solarArrays = FindObjectsOfType<SolarArray>();
                foreach (var solar in solarArrays)
                {
                    solar.CleanPanels();
                }
                LogEvent("Solar panels cleaned by dust devils!");
            };

            StartEvent(evt);
        }

        private void TriggerSystemReboot()
        {
            var evt = new GameEvent(
                EventType.SystemReboot,
                EventSeverity.Minor,
                "System Optimization",
                "Software update completed. All systems running more efficiently.",
                5f
            );

            evt.OnStart = () =>
            {
                allDevices = new List<BaseDevice>(FindObjectsOfType<BaseDevice>());
                foreach (var device in allDevices)
                {
                    if (device.Status != DeviceStatus.Failed)
                    {
                        device.Durability = Mathf.Min(device.MaxDurability, device.Durability + 10f);
                    }
                }
                LogEvent("System optimization complete! Minor durability restored to all devices.");
            };

            StartEvent(evt);
        }

        private void StartEvent(GameEvent evt)
        {
            evt.Start();
            ActiveEvents.Add(evt);
            EventHistory.Add(evt);
            OnEventStarted?.Invoke(evt);
        }

        private EventSeverity GetRandomSeverity()
        {
            float roll = Random.value;
            if (roll < 0.05f) return EventSeverity.Critical;
            if (roll < 0.2f) return EventSeverity.Severe;
            if (roll < 0.5f) return EventSeverity.Moderate;
            return EventSeverity.Minor;
        }

        private float GetDurationBySeverity(EventSeverity severity)
        {
            switch (severity)
            {
                case EventSeverity.Critical: return 120f;
                case EventSeverity.Severe: return 90f;
                case EventSeverity.Moderate: return 60f;
                default: return 30f;
            }
        }

        public void LogEvent(string message)
        {
            OnEventLog?.Invoke($"[{System.DateTime.Now:HH:mm:ss}] {message}");
        }

        public bool HasActiveEventOfType(EventType type)
        {
            return ActiveEvents.Exists(e => e.Type == type);
        }
    }
}
