namespace ChaosTower.Gameplay.Pieces
{
    // Docs/GAME_DESIGN.md → «Физика башни».
    public enum PieceState
    {
        Pooled = 0,
        Aiming = 1,   // in hand: not simulated, moved by input
        Falling = 2,  // released: dynamic, continuous collision, wind until the first contact
        Landed = 3,   // first contact
        Settled = 4,  // still for settleTime: counts for height and coins (Ф3)
        Frozen = 5,   // below the chaos zone and still: static (Ф3)
        Fallen = 6,   // below the platform: costs a heart (Ф3)
    }
}
