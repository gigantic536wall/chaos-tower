namespace ChaosTower.Core.Interfaces
{
    // What all input sources asked for during one frame; sources add into it, AimInputAggregator applies it.
    public struct AimInputFrame
    {
        // Absolute world X (the mouse cursor); the last source that sets it wins.
        public bool HasTargetX;
        public float TargetX;

        // Relative world movement (finger drag, keyboard), summed over sources.
        public float DeltaX;

        // Quarter turns: +1 = counterclockwise, −1 = clockwise.
        public int Rotate;

        public bool Drop;

        // −1 = no request, 0 = safe card, 1 = risky card.
        public int SelectCard;

        public static AimInputFrame Empty => new AimInputFrame { SelectCard = -1 };
    }
}
