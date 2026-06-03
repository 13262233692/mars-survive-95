using UnityEngine;
using UnityEngine.UI;
using MarsSurvive.Core;
using MarsSurvive.ResourceSystem;

namespace MarsSurvive.UI
{
    public class ResourceHUD : MonoBehaviour
    {
        [Header("Oxygen")]
        public Slider OxygenSlider;
        public Text OxygenText;
        public Image OxygenFill;

        [Header("Water")]
        public Slider WaterSlider;
        public Text WaterText;
        public Image WaterFill;

        [Header("Food")]
        public Slider FoodSlider;
        public Text FoodText;
        public Image FoodFill;

        [Header("Energy")]
        public Slider EnergySlider;
        public Text EnergyText;
        public Image EnergyFill;

        [Header("CO2")]
        public Slider CO2Slider;
        public Text CO2Text;

        [Header("Colors")]
        public Color SafeColor = Color.green;
        public Color WarningColor = Color.yellow;
        public Color CriticalColor = Color.red;

        private ResourceManager resourceManager;

        private void Start()
        {
            resourceManager = ResourceManager.Instance;
            if (resourceManager != null)
            {
                resourceManager.OnResourceChanged += OnResourceChanged;
            }
            InitializeSliders();
        }

        private void InitializeSliders()
        {
            OxygenSlider.minValue = 0f;
            OxygenSlider.maxValue = 1f;
            WaterSlider.minValue = 0f;
            WaterSlider.maxValue = 1f;
            FoodSlider.minValue = 0f;
            FoodSlider.maxValue = 1f;
            EnergySlider.minValue = 0f;
            EnergySlider.maxValue = 1f;
            CO2Slider.minValue = 0f;
            CO2Slider.maxValue = 1f;
        }

        private void OnResourceChanged(ResourceType type, float percentage)
        {
            switch (type)
            {
                case ResourceType.Oxygen:
                    UpdateOxygenDisplay(percentage);
                    break;
                case ResourceType.Water:
                    UpdateWaterDisplay(percentage);
                    break;
                case ResourceType.Food:
                    UpdateFoodDisplay(percentage);
                    break;
                case ResourceType.Energy:
                    UpdateEnergyDisplay(percentage);
                    break;
                case ResourceType.CarbonDioxide:
                    UpdateCO2Display(percentage);
                    break;
            }
        }

        private void UpdateOxygenDisplay(float percentage)
        {
            OxygenSlider.value = percentage;
            OxygenText.text = $"O2: {(percentage * 100):F1}%";
            OxygenFill.color = GetStatusColor(percentage);
        }

        private void UpdateWaterDisplay(float percentage)
        {
            WaterSlider.value = percentage;
            WaterText.text = $"H2O: {(percentage * 100):F1}%";
            WaterFill.color = GetStatusColor(percentage);
        }

        private void UpdateFoodDisplay(float percentage)
        {
            FoodSlider.value = percentage;
            FoodText.text = $"Food: {(percentage * 100):F1}%";
            FoodFill.color = GetStatusColor(percentage);
        }

        private void UpdateEnergyDisplay(float percentage)
        {
            EnergySlider.value = percentage;
            EnergyText.text = $"Energy: {(percentage * 100):F1}%";
            EnergyFill.color = GetStatusColor(percentage);
        }

        private void UpdateCO2Display(float percentage)
        {
            CO2Slider.value = percentage;
            CO2Text.text = $"CO2: {(percentage * 100):F1}%";
        }

        private Color GetStatusColor(float percentage)
        {
            if (percentage < 0.1f) return CriticalColor;
            if (percentage < 0.2f) return WarningColor;
            return SafeColor;
        }

        private void OnDestroy()
        {
            if (resourceManager != null)
            {
                resourceManager.OnResourceChanged -= OnResourceChanged;
            }
        }
    }
}
