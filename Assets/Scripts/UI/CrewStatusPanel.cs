using UnityEngine;
using UnityEngine.UI;
using MarsSurvive.LifeSupport;

namespace MarsSurvive.UI
{
    public class CrewStatusPanel : MonoBehaviour
    {
        public GameObject CrewMemberPrefab;
        public Transform CrewListContainer;

        [Header("Summary")]
        public Text AliveCountText;
        public Text AverageHealthText;
        public Text AverageMoraleText;

        private CrewHealth crewHealth;
        private System.Collections.Generic.List<GameObject> crewEntries = new System.Collections.Generic.List<GameObject>();

        private void Start()
        {
            crewHealth = CrewHealth.Instance;
            if (crewHealth != null)
            {
                crewHealth.OnCrewHealthChanged += UpdateCrewDisplay;
                InitializeCrewList();
            }
        }

        private void InitializeCrewList()
        {
            foreach (var entry in crewEntries)
            {
                Destroy(entry);
            }
            crewEntries.Clear();

            for (int i = 0; i < crewHealth.Crew.Count; i++)
            {
                CreateCrewEntry(i);
            }
        }

        private void CreateCrewEntry(int index)
        {
            var entry = Instantiate(CrewMemberPrefab, CrewListContainer);
            crewEntries.Add(entry);

            var crew = crewHealth.Crew[index];
            var texts = entry.GetComponentsInChildren<Text>();
            var sliders = entry.GetComponentsInChildren<Slider>();
            var buttons = entry.GetComponentsInChildren<Button>();

            foreach (var text in texts)
            {
                if (text.name == "CrewName")
                    text.text = crew.Name;
                else if (text.name == "CrewStatus")
                    text.text = crew.Status;
            }

            foreach (var slider in sliders)
            {
                slider.minValue = 0f;
                slider.maxValue = 100f;
            }

            foreach (var button in buttons)
            {
                if (button.name == "RestButton")
                {
                    int idx = index;
                    button.onClick.AddListener(() => crewHealth.RestCrewMember(idx));
                }
            }

            entry.name = $"Crew_{crew.Name}";
        }

        private void UpdateCrewDisplay()
        {
            for (int i = 0; i < crewHealth.Crew.Count && i < crewEntries.Count; i++)
            {
                var crew = crewHealth.Crew[i];
                var entry = crewEntries[i];

                var texts = entry.GetComponentsInChildren<Text>();
                var sliders = entry.GetComponentsInChildren<Slider>();
                var images = entry.GetComponentsInChildren<Image>();

                foreach (var text in texts)
                {
                    if (text.name == "CrewStatus")
                    {
                        text.text = crew.IsAlive ? crew.Status : "DECEASED";
                        text.color = crew.IsAlive ? (crew.Health > 50f ? Color.green : Color.yellow) : Color.red;
                    }
                }

                foreach (var slider in sliders)
                {
                    if (slider.name == "HealthSlider")
                    {
                        slider.value = crew.Health;
                        var fill = slider.fillRect.GetComponent<Image>();
                        if (fill != null)
                        {
                            fill.color = crew.Health > 50f ? Color.green : (crew.Health > 20f ? Color.yellow : Color.red);
                        }
                    }
                    else if (slider.name == "MoraleSlider")
                    {
                        slider.value = crew.Morale;
                    }
                    else if (slider.name == "FatigueSlider")
                    {
                        slider.value = crew.Fatigue;
                    }
                }

                var canvasGroup = entry.GetComponent<CanvasGroup>();
                if (canvasGroup != null)
                {
                    canvasGroup.alpha = crew.IsAlive ? 1f : 0.4f;
                }
            }

            UpdateSummary();
        }

        private void UpdateSummary()
        {
            AliveCountText.text = $"Alive: {crewHealth.GetAliveCrewCount()}/{crewHealth.Crew.Count}";
            AverageHealthText.text = $"Avg Health: {crewHealth.GetAverageHealth():F0}%";
            AverageMoraleText.text = $"Avg Morale: {crewHealth.GetAverageMorale():F0}%";
        }

        private void OnDestroy()
        {
            if (crewHealth != null)
            {
                crewHealth.OnCrewHealthChanged -= UpdateCrewDisplay;
            }
        }
    }
}
