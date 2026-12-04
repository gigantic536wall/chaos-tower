using System;
using ChaosTower.Core.Interfaces;

namespace ChaosTower.Tests.EditMode
{
    // ISaveStorage in memory; Deferred keeps the load callback until Answer() (a slow cloud).
    internal sealed class MemoryStorage : ISaveStorage
    {
        private Action<string> _pending;

        public string Data;
        public bool Deferred;
        public int Writes;
        public bool LastFlush;

        public void Load(Action<string> onLoaded)
        {
            if (Deferred)
                _pending = onLoaded;
            else
                onLoaded?.Invoke(Data);
        }

        public void Answer() => _pending?.Invoke(Data);

        public void Save(string data, bool flush, Action<bool> onDone)
        {
            Data = data;
            Writes++;
            LastFlush = flush;
            onDone?.Invoke(true);
        }
    }
}
