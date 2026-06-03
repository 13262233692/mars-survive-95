using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using MarsSurvive.Events;

namespace MarsSurvive.UI
{
    public class EventLogPanel : MonoBehaviour
    {
        public Text EventLogText;
        public ScrollRect ScrollRect;
        public int MaxLogEntries = 50;

        [Header("Active Events")]
        public Transform ActiveEventsContainer;
        public GameObject ActiveEventPrefab;

        private List<string> logEntries = new List<string>();
        private EventManager eventManager;

        private void Start()
        {
            eventManager = EventManager.Instance;
            if (eventManager != null)
            {
                eventManager.OnEventLog += AddLogEntry;
                eventManager.OnEventStarted += OnEventStarted;
                eventManager.OnEventEnded += OnEventEnded;
            }
            AddLogEntry("[SYSTEM] Mars Base Survival System Online...");
        }

        private void Update()
        {
            UpdateActiveEvents();
        }

        public void AddLogEntry(string message)
        {
            logEntries.Add(message);
            if (logEntries.Count > MaxLogEntries)
            {
                logEntries.RemoveAt(0);
            }
            UpdateLogDisplay();
        }

        private void UpdateLogDisplay()
        {
            EventLogText.text = string.Join("\n", logEntries);
            Canvas.ForceUpdateCanvases();
            ScrollRect.verticalNormalizedPosition = 0f;
        }

        private void OnEventStarted(GameEvent evt)
        {
            AddLogEntry($"[EVENT] {evt.Title} - {evt.Description}");
            CreateActiveEventUI(evt);
        }

        private void OnEventEnded(GameEvent evt)
        {
            AddLogEntry($"[END] {evt.Title} has concluded.");
            RemoveActiveEventUI(evt);
        }

        private void CreateActiveEventUI(GameEvent evt)
        {
            var eventObj = Instantiate(ActiveEventPrefab, ActiveEventsContainer);
            eventObj.name = $"ActiveEvent_{evt.Type}";

            var texts = eventObj.GetComponentsInChildren<Text>();
            foreach (var text in texts)
            {
                if (text.name == "EventTitle")
                {
                    text.text = evt.Title;
                    text.color = ColorUtility.TryParseHtmlString(evt.GetSeverityColor(), out var color) ? color : Color.white;
                }
                else if (text.name == "EventTimer")
                {
                    text.text = $"{evt.RemainingTime:F1}s";
                }
            }

            var images = eventObj.GetComponentsInChildren<Image>();
            foreach (var img in images)
            {
                if (img.name == "SeverityIndicator")
                {
                    img.color = ColorUtility.TryParseHtmlString(evt.GetSeverityColor(), out var color) ? color : Color.white;
                }
            }
        }

        private void UpdateActiveEvents()
        {
            if (eventManager == null) return;

            for (int i = 0; i < eventManager.ActiveEvents.Count && i < ActiveEventsContainer.childCount; i++)
            {
                var evt = eventManager.ActiveEvents[i];
                var eventObj = ActiveEventsContainer.GetChild(i).gameObject;

                var texts = eventObj.GetComponentsInChildren<Text>();
                foreach (var text in texts)
                {
                    if (text.name == "EventTimer")
                    {
                        text.text = $"{evt.RemainingTime:F1}s";
                    }
                }

                var sliders = eventObj.GetComponentsInChildren<Slider>();
                foreach (var slider in sliders)
                {
                    slider.minValue = 0f;
                    slider.maxValue = evt.Duration;
                    slider.value = evt.RemainingTime;
                }
            }
        }

        private void RemoveActiveEventUI(GameEvent evt)
        {
            for (int i = 0; i < ActiveEventsContainer.childCount; i++)
            {
                var child = ActiveEventsContainer.GetChild(i);
                if (child.name == $"ActiveEvent_{evt.Type}")
                {
                    Destroy(child.gameObject);
                    break;
                }
            }
        }

        private void OnDestroy()
        {
            if (eventManager != null)
            {
                eventManager.OnEventLog -= AddLogEntry;
                eventManager.OnEventStarted -= OnEventStarted;
                eventManager.OnEventEnded -= OnEventEnded;
            }
        }
    }
}
