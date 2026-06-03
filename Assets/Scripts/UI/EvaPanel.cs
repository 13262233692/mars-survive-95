using UnityEngine;
using UnityEngine.UI;
using MarsSurvive.EVA;

namespace MarsSurvive.UI
{
    public class EvaPanel : MonoBehaviour
    {
        [Header("Rover Selection")]
        public Dropdown RoverDropdown;

        [Header("Rover Status")]
        public Text RoverNameText;
        public Text RoverStatusText;
        public Slider BatterySlider;
        public Text BatteryText;
        public Slider HealthSlider;
        public Text HealthText;
        public Text DistanceText;
        public Text CargoText;

        [Header("Mission Selection")]
        public Dropdown MissionDropdown;
        public Slider DistanceSlider;
        public Text DistanceValueText;
        public Text MissionDescriptionText;
        public Text RiskText;

        [Header("Mission Buttons")]
        public Button StartMissionButton;
        public Button RecallButton;
        public Button RepairButton;

        [Header("Cargo Display")]
        public Text IceCargoText;
        public Text RegolithCargoText;
        public Text RocksCargoText;

        [Header("Mission History")]
        public Text MissionHistoryText;

        private EvaMissionManager evaManager;
        private int selectedRoverIndex = 0;

        private void Start()
        {
            evaManager = EvaMissionManager.Instance;
            InitializeUI();
        }

        private void InitializeUI()
        {
            if (evaManager == null) return;

            RoverDropdown.options.Clear();
            for (int i = 0; i < evaManager.Rovers.Count; i++)
            {
                RoverDropdown.options.Add(new Dropdown.OptionData(evaManager.Rovers[i].RoverName));
            }
            RoverDropdown.value = 0;
            RoverDropdown.onValueChanged.AddListener(OnRoverSelected);

            MissionDropdown.options.Clear();
            foreach (var template in evaManager.MissionTemplates)
            {
                MissionDropdown.options.Add(new Dropdown.OptionData(template.Name));
            }
            MissionDropdown.value = 0;
            MissionDropdown.onValueChanged.AddListener(OnMissionSelected);

            DistanceSlider.onValueChanged.AddListener(OnDistanceChanged);

            StartMissionButton.onClick.AddListener(StartSelectedMission);
            RecallButton.onClick.AddListener(RecallSelectedRover);
            RepairButton.onClick.AddListener(RepairSelectedRover);

            UpdateRoverStatus();
            UpdateMissionInfo();
        }

        private void Update()
        {
            if (evaManager == null) return;
            UpdateRoverStatus();
            UpdateButtons();
        }

        private void OnRoverSelected(int index)
        {
            selectedRoverIndex = index;
            UpdateRoverStatus();
            UpdateMissionInfo();
        }

        private void OnMissionSelected(int index)
        {
            UpdateMissionInfo();
        }

        private void OnDistanceChanged(float value)
        {
            DistanceValueText.text = $"{value:F1} km";
            UpdateRiskDisplay();
        }

        private void UpdateRoverStatus()
        {
            if (evaManager == null) return;

            var rover = evaManager.GetRover(selectedRoverIndex);
            if (rover == null) return;

            RoverNameText.text = $"{rover.RoverName} ({rover.Type})";
            RoverStatusText.text = rover.Status.ToString();
            RoverStatusText.color = GetStatusColor(rover.Status);

            BatterySlider.value = rover.GetBatteryPercentage();
            BatteryText.text = $"Battery: {(rover.GetBatteryPercentage() * 100):F0}%";

            HealthSlider.value = rover.GetHealthPercentage();
            HealthText.text = $"Health: {(rover.GetHealthPercentage() * 100):F0}%";

            DistanceText.text = $"Distance: {rover.DistanceFromBase:F1} km";
            CargoText.text = $"Cargo: {rover.CurrentCargo:F1}/{rover.CargoCapacity:F1}";

            IceCargoText.text = $"Ice: {rover.IceCollected:F1}";
            RegolithCargoText.text = $"Regolith: {rover.RegolithCollected:F1}";
            RocksCargoText.text = $"Rocks: {rover.RockSamplesCollected:F1}";

            UpdateMissionHistory();
        }

        private void UpdateMissionInfo()
        {
            if (evaManager == null) return;

            var rover = evaManager.GetRover(selectedRoverIndex);
            var template = evaManager.MissionTemplates[MissionDropdown.value];

            MissionDescriptionText.text = template.Description;
            DistanceSlider.maxValue = rover != null ? rover.MaxRange : 10f;
            DistanceSlider.value = template.BaseDistance;
            DistanceValueText.text = $"{template.BaseDistance:F1} km";

            UpdateRiskDisplay();
        }

        private void UpdateRiskDisplay()
        {
            if (evaManager == null) return;

            var template = evaManager.MissionTemplates[MissionDropdown.value];
            float distance = DistanceSlider.value;
            float riskLevel = template.RiskMultiplier * (1f + distance * evaManager.BaseRiskPerKm);

            string riskText;
            Color riskColor;

            if (riskLevel < 1.2f)
            {
                riskText = "Low";
                riskColor = Color.green;
            }
            else if (riskLevel < 1.8f)
            {
                riskText = "Medium";
                riskColor = Color.yellow;
            }
            else if (riskLevel < 2.5f)
            {
                riskText = "High";
                riskColor = new Color(1f, 0.5f, 0f);
            }
            else
            {
                riskText = "Extreme";
                riskColor = Color.red;
            }

            RiskText.text = $"Risk: {riskText}";
            RiskText.color = riskColor;
        }

        private void UpdateButtons()
        {
            if (evaManager == null) return;

            var rover = evaManager.GetRover(selectedRoverIndex);
            if (rover == null) return;

            bool canStartMission = rover.Status == RoverStatus.Docked && rover.GetBatteryPercentage() >= 0.2f;
            StartMissionButton.interactable = canStartMission;

            bool canRecall = rover.Status == RoverStatus.Traveling || rover.Status == RoverStatus.Collecting;
            RecallButton.interactable = canRecall;

            bool canRepair = rover.Status == RoverStatus.BrokenDown;
            RepairButton.interactable = canRepair;
        }

        private void StartSelectedMission()
        {
            if (evaManager == null) return;

            var missionType = evaManager.MissionTemplates[MissionDropdown.value].Type;
            float distance = DistanceSlider.value;

            evaManager.StartMission(selectedRoverIndex, missionType, distance);
        }

        private void RecallSelectedRover()
        {
            evaManager?.RecallRover(selectedRoverIndex);
        }

        private void RepairSelectedRover()
        {
            evaManager?.RepairRover(selectedRoverIndex);
        }

        private void UpdateMissionHistory()
        {
            if (evaManager == null || MissionHistoryText == null) return;

            string history = "Recent Missions:\n";
            int count = 0;

            for (int i = evaManager.MissionHistory.Count - 1; i >= 0 && count < 5; i--)
            {
                var record = evaManager.MissionHistory[i];
                string status = record.Success ? "✓" : "✗";
                history += $"{status} {record.RoverName}";
                if (record.Success)
                {
                    history += $" - Ice:{record.IceCollected:F0} Reg:{record.RegolithCollected:F0}";
                }
                history += "\n";
                count++;
            }

            if (count == 0)
            {
                history += "No missions completed yet";
            }

            MissionHistoryText.text = history;
        }

        private Color GetStatusColor(RoverStatus status)
        {
            switch (status)
            {
                case RoverStatus.Docked:
                    return Color.green;
                case RoverStatus.Traveling:
                case RoverStatus.Collecting:
                case RoverStatus.Returning:
                    return Color.cyan;
                case RoverStatus.BrokenDown:
                    return Color.red;
                case RoverStatus.Lost:
                    return Color.magenta;
                default:
                    return Color.yellow;
            }
        }
    }
}
