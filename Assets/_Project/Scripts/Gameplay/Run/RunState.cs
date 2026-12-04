namespace ChaosTower.Gameplay.Run
{
    // Docs/GAME_DESIGN.md → «Забег».
    public enum RunState
    {
        Menu = 0,
        Playing = 1,
        Collapse = 2,
        ReviveOffer = 3, // Ф7: the revive popup; until then the run goes straight to Results
        Results = 4,
    }
}
