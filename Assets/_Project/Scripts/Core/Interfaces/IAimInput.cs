namespace ChaosTower.Core.Interfaces
{
    // Combined aim input for the piece in hand. Requests (rotate, drop, card) last exactly one frame.
    public interface IAimInput
    {
        // World X of the aim, clamped to the limits.
        float AimX { get; }

        // Accumulated rotation 0…3 (× 90°, counterclockwise).
        int QuarterTurns { get; }

        // Quarter turns requested this frame (signed).
        int RotateThisFrame { get; }

        bool DropRequested { get; }

        // −1 = none, 0 = safe card, 1 = risky card.
        int CardRequested { get; }

        // Off while a screen or popup is open or no piece is in hand: requests are discarded.
        bool Enabled { get; set; }

        void SetLimits(float minX, float maxX);

        void SetAim(float x, int quarterTurns);
    }
}
