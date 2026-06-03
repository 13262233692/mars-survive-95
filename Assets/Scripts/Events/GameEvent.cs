using System;

namespace MarsSurvive.Events
{
    public class GameEvent
    {
        public EventType Type;
        public EventSeverity Severity;
        public string Title;
        public string Description;
        public float Duration;
        public float RemainingTime;
        public bool IsActive;
        public Action OnStart;
        public Action OnEnd;
        public Action<float> OnUpdate;

        public GameEvent(EventType type, EventSeverity severity, string title, string description, float duration)
        {
            Type = type;
            Severity = severity;
            Title = title;
            Description = description;
            Duration = duration;
            RemainingTime = duration;
            IsActive = false;
        }

        public void Start()
        {
            IsActive = true;
            OnStart?.Invoke();
        }

        public void Update(float deltaTime)
        {
            if (!IsActive) return;

            RemainingTime -= deltaTime;
            OnUpdate?.Invoke(deltaTime);

            if (RemainingTime <= 0)
            {
                End();
            }
        }

        public void End()
        {
            IsActive = false;
            OnEnd?.Invoke();
        }

        public string GetSeverityColor()
        {
            switch (Severity)
            {
                case EventSeverity.Minor: return "#FFFF00";
                case EventSeverity.Moderate: return "#FFA500";
                case EventSeverity.Severe: return "#FF4500";
                case EventSeverity.Critical: return "#FF0000";
                default: return "#FFFFFF";
            }
        }
    }
}
