using System;

namespace ChaosTower.Core.Platform
{
    // Picks the platform: a real adapter registers itself in Override before the scene loads (D14), otherwise the
    // caller's simulation is used. One of the two allowed statics (with GameLog).
    public static class PlatformFactory
    {
        public static Func<IPlatformService> Override { get; set; }

        public static IPlatformService Create(Func<IPlatformService> fallback) =>
            Override != null ? Override() : fallback();
    }
}
