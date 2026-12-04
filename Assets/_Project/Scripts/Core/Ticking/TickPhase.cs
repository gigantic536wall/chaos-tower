namespace ChaosTower.Core.Ticking
{
    // Order of one frame: input is read first, physics steps on it, logic reacts to the step, the camera follows last.
    public enum TickPhase
    {
        Input = 0,
        Physics = 1,
        Logic = 2,
        Camera = 3,
    }
}
