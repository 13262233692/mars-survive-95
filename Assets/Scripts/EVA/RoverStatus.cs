namespace MarsSurvive.EVA
{
    public enum RoverStatus
    {
        Docked,
        Deploying,
        Traveling,
        Collecting,
        Returning,
        Docking,
        BrokenDown,
        Lost
    }

    public enum RoverType
    {
        Exploration,
        Science,
        HeavyTransport
    }

    public enum MissionType
    {
        IceProspecting,
        RockSampling,
        ScienceExperiment,
        RepairMission,
        Scouting
    }
}
