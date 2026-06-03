using UnityEngine;
using UnityEngine.UI;
using MarsSurvive.ResourceSystem;
using MarsSurvive.LifeSupport;
using MarsSurvive.ISRU;

namespace MarsSurvive
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance;

        [Header("Game State")]
        public float GameTime = 0f;
        public int SolCount = 0;
        public bool IsPaused = false;
        public bool GameOver = false;
        public float TimeScale = 1f;

        [Header("UI References")]
        public Text GameTimeText;
        public Text SolText;
        public Text StatusText;
        public GameObject GameOverPanel;

        [Header("Game Settings")]
        public float SolDuration = 88775f;
        public float TimeSpeedMultiplier = 100f;

        private ResourceManager resourceManager;
        private CrewHealth crewHealth;

        public event System.Action OnGameOver;
        public event System.Action<bool> OnPauseChanged;

        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);

            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            resourceManager = ResourceManager.Instance;
            crewHealth = CrewHealth.Instance;

            if (crewHealth != null)
            {
                crewHealth.OnCrewDied += CheckGameOver;
            }

            InitializeBaseSystems();
        }

        private void Update()
        {
            if (IsPaused || GameOver) return;

            float deltaTime = Time.deltaTime * TimeScale * TimeSpeedMultiplier;
            GameTime += deltaTime;

            if (GameTime >= SolDuration)
            {
                GameTime -= SolDuration;
                SolCount++;
            }

            UpdateTimeDisplay();
            CheckGameOver();
        }

        private void InitializeBaseSystems()
        {
            var systems = new GameObject("BaseSystems");

            var resourceObj = new GameObject("ResourceManager");
            resourceObj.transform.parent = systems.transform;
            resourceObj.AddComponent<ResourceManager>();

            var crewObj = new GameObject("CrewHealth");
            crewObj.transform.parent = systems.transform;
            crewObj.AddComponent<CrewHealth>();

            var eventObj = new GameObject("EventManager");
            eventObj.transform.parent = systems.transform;
            eventObj.AddComponent<Events.EventManager>();

            CreateLifeSupportSystems(systems.transform);
            CreateISRUSystems(systems.transform);
            CreateResourceCycles(systems.transform);
            CreateEVASystem(systems.transform);
        }

        private void CreateEVASystem(Transform parent)
        {
            var evaObj = new GameObject("EvaMissionManager");
            evaObj.transform.parent = parent;
            evaObj.AddComponent<EVA.EvaMissionManager>();
        }

        private void CreateLifeSupportSystems(Transform parent)
        {
            var thermalObj = new GameObject("ThermalControl");
            thermalObj.transform.parent = parent;
            var thermal = thermalObj.AddComponent<ThermalControl>();
            thermal.DeviceName = "Thermal Control System";
            thermal.EnergyConsumption = 15f;

            var pressureObj = new GameObject("PressureControl");
            pressureObj.transform.parent = parent;
            var pressure = pressureObj.AddComponent<PressureControl>();
            pressure.DeviceName = "Pressure Control System";
            pressure.EnergyConsumption = 10f;

            var wasteObj = new GameObject("WasteManagement");
            wasteObj.transform.parent = parent;
            var waste = wasteObj.AddComponent<WasteManagement>();
            waste.DeviceName = "Waste Recycling";
            waste.EnergyConsumption = 8f;
        }

        private void CreateISRUSystems(Transform parent)
        {
            var solarObj = new GameObject("SolarArray");
            solarObj.transform.parent = parent;
            var solar = solarObj.AddComponent<SolarArray>();
            solar.DeviceName = "Solar Panel Array";

            var moxieObj = new GameObject("MOXIE");
            moxieObj.transform.parent = parent;
            var moxie = moxieObj.AddComponent<MOXIE>();
            moxie.DeviceName = "MOXIE Oxygen Generator";
            moxie.EnergyConsumption = 25f;

            var electrolyzerObj = new GameObject("Electrolyzer");
            electrolyzerObj.transform.parent = parent;
            var electrolyzer = electrolyzerObj.AddComponent<Electrolyzer>();
            electrolyzer.DeviceName = "Water Electrolyzer";
            electrolyzer.EnergyConsumption = 20f;

            var sabatierObj = new GameObject("SabatierReactor");
            sabatierObj.transform.parent = parent;
            var sabatier = sabatierObj.AddComponent<SabatierReactor>();
            sabatier.DeviceName = "Sabatier Reactor";
            sabatier.EnergyConsumption = 18f;

            var minerObj = new GameObject("IceMiner");
            minerObj.transform.parent = parent;
            var miner = minerObj.AddComponent<IceMiner>();
            miner.DeviceName = "Ice Mining Drill";
            miner.EnergyConsumption = 30f;

            var melterObj = new GameObject("IceMelter");
            melterObj.transform.parent = parent;
            var melter = melterObj.AddComponent<IceMelter>();
            melter.DeviceName = "Ice Melter";
            melter.EnergyConsumption = 22f;
        }

        private void CreateResourceCycles(Transform parent)
        {
            var oxygenObj = new GameObject("OxygenCycle");
            oxygenObj.transform.parent = parent;
            var oxygen = oxygenObj.AddComponent<ResourceSystem.OxygenCycle>();
            oxygen.DeviceName = "Oxygen Generation System";
            oxygen.EnergyConsumption = 12f;

            var waterObj = new GameObject("WaterCycle");
            waterObj.transform.parent = parent;
            var water = waterObj.AddComponent<ResourceSystem.WaterCycle>();
            water.DeviceName = "Water Recovery System";
            water.EnergyConsumption = 10f;

            var foodObj = new GameObject("FoodProduction");
            foodObj.transform.parent = parent;
            var food = foodObj.AddComponent<ResourceSystem.FoodProduction>();
            food.DeviceName = "Hydroponics Farm";
            food.EnergyConsumption = 15f;
        }

        private void UpdateTimeDisplay()
        {
            if (GameTimeText != null)
            {
                int hours = (int)(GameTime / 3600f);
                int minutes = (int)((GameTime % 3600f) / 60f);
                int seconds = (int)(GameTime % 60f);
                GameTimeText.text = $"{hours:00}:{minutes:00}:{seconds:00}";
            }

            if (SolText != null)
            {
                SolText.text = $"Sol {SolCount}";
            }
        }

        private void CheckGameOver()
        {
            if (crewHealth == null) return;

            if (crewHealth.GetAliveCrewCount() == 0)
            {
                TriggerGameOver("All crew members have perished.");
                return;
            }

            if (resourceManager != null && resourceManager.HasCriticalResource())
            {
                var oxygen = resourceManager.GetResource(Core.ResourceType.Oxygen);
                if (oxygen != null && oxygen.CurrentAmount <= 0)
                {
                    TriggerGameOver("Oxygen depleted. Crew suffocated.");
                    return;
                }
            }
        }

        private void TriggerGameOver(string reason)
        {
            GameOver = true;
            if (GameOverPanel != null)
            {
                GameOverPanel.SetActive(true);
                var text = GameOverPanel.GetComponentInChildren<Text>();
                if (text != null)
                {
                    text.text = $"MISSION FAILED\n\n{reason}\n\nSurvived: {SolCount} Sols";
                }
            }
            OnGameOver?.Invoke();
        }

        public void TogglePause()
        {
            IsPaused = !IsPaused;
            Time.timeScale = IsPaused ? 0f : 1f;
            OnPauseChanged?.Invoke(IsPaused);

            if (StatusText != null)
            {
                StatusText.text = IsPaused ? "PAUSED" : "";
            }
        }

        public void SetTimeSpeed(float speed)
        {
            TimeScale = Mathf.Clamp(speed, 0.1f, 10f);
        }

        public void RestartGame()
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
        }

        private void OnDestroy()
        {
            if (crewHealth != null)
            {
                crewHealth.OnCrewDied -= CheckGameOver;
            }
        }
    }
}
