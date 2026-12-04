using System;

namespace ChaosTower.Core
{
    [Flags]
    public enum PauseReason
    {
        None = 0,
        Ad = 1 << 0,
        TabHidden = 1 << 1,
        Menu = 1 << 2,
        Platform = 1 << 3,
    }
}
