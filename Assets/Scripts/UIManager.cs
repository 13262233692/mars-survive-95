using UnityEngine;
using UnityEngine.UI;

namespace MarsSurvive.UI
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance;

        [Header("Main Panels")]
        public GameObject ResourcePanel;
        public GameObject DevicePanel;
        public GameObject CrewPanel;
        public GameObject LifeSupportPanel;
        public GameObject EventLogPanel;
        public GameObject EVAPanel;

        [Header("Buttons")]
        public Button ResourceButton;
        public Button DeviceButton;
        public Button CrewButton;
        public Button LifeSupportButton;
        public Button EventLogButton;
        public Button EVAButton;

        [Header("Time Control")]
        public Button PauseButton;
        public Button Speed1Button;
        public Button Speed2Button;
        public Button Speed3Button;
        public Text SpeedText;

        private GameObject currentActivePanel;

        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
        }

        private void Start()
        {
            SetupButtons();
            ShowPanel(ResourcePanel);
        }

        private void SetupButtons()
        {
            if (ResourceButton != null)
                ResourceButton.onClick.AddListener(() => ShowPanel(ResourcePanel));
            if (DeviceButton != null)
                DeviceButton.onClick.AddListener(() => ShowPanel(DevicePanel));
            if (CrewButton != null)
                CrewButton.onClick.AddListener(() => ShowPanel(CrewPanel));
            if (LifeSupportButton != null)
                LifeSupportButton.onClick.AddListener(() => ShowPanel(LifeSupportPanel));
            if (EventLogButton != null)
                EventLogButton.onClick.AddListener(() => ShowPanel(EventLogPanel));
            if (EVAButton != null)
                EVAButton.onClick.AddListener(() => ShowPanel(EVAPanel));

            if (PauseButton != null)
                PauseButton.onClick.AddListener(TogglePause);
            if (Speed1Button != null)
                Speed1Button.onClick.AddListener(() => SetSpeed(1f));
            if (Speed2Button != null)
                Speed2Button.onClick.AddListener(() => SetSpeed(2f));
            if (Speed3Button != null)
                Speed3Button.onClick.AddListener(() => SetSpeed(5f));
        }

        public void ShowPanel(GameObject panel)
        {
            if (currentActivePanel != null)
                currentActivePanel.SetActive(false);

            currentActivePanel = panel;
            if (currentActivePanel != null)
                currentActivePanel.SetActive(true);

            UpdateButtonStates();
        }

        private void UpdateButtonStates()
        {
            SetButtonColor(ResourceButton, currentActivePanel == ResourcePanel);
            SetButtonColor(DeviceButton, currentActivePanel == DevicePanel);
            SetButtonColor(CrewButton, currentActivePanel == CrewPanel);
            SetButtonColor(LifeSupportButton, currentActivePanel == LifeSupportPanel);
            SetButtonColor(EventLogButton, currentActivePanel == EventLogPanel);
            SetButtonColor(EVAButton, currentActivePanel == EVAPanel);
        }

        private void SetButtonColor(Button button, bool isActive)
        {
            if (button == null) return;
            var image = button.GetComponent<Image>();
            if (image != null)
            {
                image.color = isActive ? new Color(0.3f, 0.6f, 0.9f) : Color.white;
            }
        }

        private void TogglePause()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.TogglePause();
                UpdatePauseButton();
            }
        }

        private void UpdatePauseButton()
        {
            if (PauseButton == null) return;
            var text = PauseButton.GetComponentInChildren<Text>();
            if (text != null)
            {
                text.text = GameManager.Instance.IsPaused ? "▶" : "⏸";
            }
        }

        private void SetSpeed(float speed)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetTimeSpeed(speed);
                if (SpeedText != null)
                {
                    SpeedText.text = $"{speed}x";
                }
            }
        }
    }
}
