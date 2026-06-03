using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using MarsSurvive.Core;

namespace MarsSurvive.UI
{
    public class DevicePanel : MonoBehaviour
    {
        public GameObject DeviceEntryPrefab;
        public Transform DeviceListContainer;

        private List<BaseDevice> allDevices = new List<BaseDevice>();
        private List<GameObject> deviceEntries = new List<GameObject>();

        private void Start()
        {
            RefreshDeviceList();
        }

        private void Update()
        {
            UpdateDeviceStatus();
        }

        public void RefreshDeviceList()
        {
            foreach (var entry in deviceEntries)
            {
                Destroy(entry);
            }
            deviceEntries.Clear();

            allDevices = new List<BaseDevice>(FindObjectsOfType<BaseDevice>());

            foreach (var device in allDevices)
            {
                CreateDeviceEntry(device);
            }
        }

        private void CreateDeviceEntry(BaseDevice device)
        {
            var entry = Instantiate(DeviceEntryPrefab, DeviceListContainer);
            deviceEntries.Add(entry);

            var texts = entry.GetComponentsInChildren<Text>();
            var buttons = entry.GetComponentsInChildren<Button>();
            var sliders = entry.GetComponentsInChildren<Slider>();

            foreach (var text in texts)
            {
                if (text.name == "DeviceName")
                    text.text = device.DeviceName;
                else if (text.name == "DeviceStatus")
                    text.text = device.Status.ToString();
            }

            foreach (var slider in sliders)
            {
                if (slider.name == "DurabilitySlider")
                {
                    slider.minValue = 0f;
                    slider.maxValue = 1f;
                    slider.value = device.GetDurabilityPercentage();
                }
            }

            foreach (var button in buttons)
            {
                if (button.name == "ToggleButton")
                {
                    button.onClick.AddListener(() => ToggleDevice(device));
                    UpdateToggleButtonText(button, device);
                }
                else if (button.name == "RepairButton")
                {
                    button.onClick.AddListener(() => RepairDevice(device));
                }
            }

            entry.name = $"Device_{device.DeviceName}";
        }

        private void UpdateDeviceStatus()
        {
            for (int i = 0; i < allDevices.Count && i < deviceEntries.Count; i++)
            {
                var device = allDevices[i];
                var entry = deviceEntries[i];

                var texts = entry.GetComponentsInChildren<Text>();
                var sliders = entry.GetComponentsInChildren<Slider>();
                var buttons = entry.GetComponentsInChildren<Button>();

                foreach (var text in texts)
                {
                    if (text.name == "DeviceStatus")
                    {
                        text.text = $"{device.Status} ({(device.IsActive ? "ON" : "OFF")})";
                        text.color = GetStatusColor(device.Status);
                    }
                }

                foreach (var slider in sliders)
                {
                    if (slider.name == "DurabilitySlider")
                    {
                        slider.value = device.GetDurabilityPercentage();
                        var fill = slider.fillRect.GetComponent<Image>();
                        if (fill != null)
                        {
                            fill.color = device.GetDurabilityPercentage() < 0.3f ? Color.red : Color.green;
                        }
                    }
                }

                foreach (var button in buttons)
                {
                    if (button.name == "ToggleButton")
                    {
                        UpdateToggleButtonText(button, device);
                    }
                }
            }
        }

        private void ToggleDevice(BaseDevice device)
        {
            device.ToggleDevice();
        }

        private void RepairDevice(BaseDevice device)
        {
            device.Repair();
        }

        private void UpdateToggleButtonText(Button button, BaseDevice device)
        {
            var text = button.GetComponentInChildren<Text>();
            if (text != null)
            {
                text.text = device.IsActive ? "OFF" : "ON";
            }
        }

        private Color GetStatusColor(DeviceStatus status)
        {
            switch (status)
            {
                case DeviceStatus.Operational: return Color.green;
                case DeviceStatus.Degraded: return Color.yellow;
                case DeviceStatus.Failed: return Color.red;
                case DeviceStatus.MaintenanceRequired: return Color.cyan;
                default: return Color.white;
            }
        }
    }
}
