namespace ChaosTower.Gameplay.Save
{
    // One step FromVersion → FromVersion + 1. A renamed field stays with [Obsolete]; the step moves its value.
    public interface ISaveMigration
    {
        int FromVersion { get; }

        void Apply(GameProgress progress);
    }
}
