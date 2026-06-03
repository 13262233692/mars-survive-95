namespace MarsSurvive.Events
{
    public enum EventType
    {
        DustStorm,
        SolarFlare,
        EquipmentFailure,
        MicroMeteorite,
        PressureLeak,
        IceDepositFound,
        SolarPanelCleaningRain,
        SystemReboot,
        CrewSick,
        CommunicationBlackout
    }

    public enum EventSeverity
    {
        Minor,
        Moderate,
        Severe,
        Critical
    }
}
