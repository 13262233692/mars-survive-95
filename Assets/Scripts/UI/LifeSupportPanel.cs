using UnityEngine;
using UnityEngine.UI;
using MarsSurvive.LifeSupport;

namespace MarsSurvive.UI
{
    public class LifeSupportPanel : MonoBehaviour
    {
        [Header("Temperature")]
        public Text TemperatureText;
        public Slider TemperatureSlider;
        public Image TemperatureIndicator;

        [Header("Pressure")]
        public Text PressureText;
        public Slider PressureSlider;
        public Image PressureIndicator;

        [Header("Status Colors")]
        public Color SafeColor = Color.green;
        public Color WarningColor = Color.yellow;
        public Color DangerColor = Color.red;

        private ThermalControl thermalControl;
        private PressureControl pressureControl;

        private void Start()
        {
            thermalControl = FindObjectOfType<ThermalControl>();
            pressureControl = FindObjectOfType<PressureControl>();

            InitializeSliders();
        }

        private void InitializeSliders()
        {
            TemperatureSlider.minValue = -50f;
            TemperatureSlider.maxValue = 50f;

            PressureSlider.minValue = 0f;
            PressureSlider.maxValue = 150f;
        }

        private void Update()
        {
            UpdateTemperatureDisplay();
            UpdatePressureDisplay();
        }

        private void UpdateTemperatureDisplay()
        {
            if (thermalControl == null) return;

            TemperatureText.text = $"{thermalControl.CurrentTemperature:F1}°C";
            TemperatureSlider.value = thermalControl.CurrentTemperature;

            if (thermalControl.IsTemperatureSafe())
            {
                TemperatureIndicator.color = SafeColor;
            }
            else if (thermalControl.GetTemperatureStatus() < 0)
            {
                TemperatureIndicator.color = Color.cyan;
                TemperatureText.text += " (COLD)";
            }
            else
            {
                TemperatureIndicator.color = DangerColor;
                TemperatureText.text += " (HOT)";
            }
        }

        private void UpdatePressureDisplay()
        {
            if (pressureControl == null) return;

            PressureText.text = $"{pressureControl.CurrentPressure:F1} kPa";
            PressureSlider.value = pressureControl.CurrentPressure;

            if (pressureControl.IsPressureSafe())
            {
                PressureIndicator.color = SafeColor;
            }
            else if (pressureControl.GetPressureStatus() < 0)
            {
                PressureIndicator.color = DangerColor;
                PressureText.text += " (LOW)";
            }
            else
            {
                PressureIndicator.color = WarningColor;
                PressureText.text += " (HIGH)";
            }
        }

        public void SealLeak()
        {
            if (pressureControl != null)
            {
                pressureControl.SealLeak();
            }
        }
    }
}
