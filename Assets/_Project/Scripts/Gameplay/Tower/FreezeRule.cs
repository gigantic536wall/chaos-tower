using ChaosTower.Gameplay.Pieces;

namespace ChaosTower.Gameplay.Tower
{
    // D3 «зона хаоса»: only pieces near the top stay dynamic. A settled piece freezes once it is entirely below the
    // chaos floor (top − chaosZone) and has been still for freezeAfter seconds.
    public static class FreezeRule
    {
        public static bool ShouldFreeze(PieceState state, float pieceTop, float stillTime, float chaosFloor, float freezeAfter) =>
            state == PieceState.Settled && pieceTop < chaosFloor && stillTime >= freezeAfter;
    }
}
