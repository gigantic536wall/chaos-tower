using System;
using System.Collections.Generic;
using ChaosTower.UI.Screens;

namespace ChaosTower.UI
{
    // Overlay screens opened on top of each other (pause → settings). Back closes the top one if it allows it.
    public sealed class ScreenStack
    {
        private readonly List<UiScreen> _open = new List<UiScreen>(4);

        public event Action Changed;

        public int Count => _open.Count;
        public UiScreen Top => _open.Count > 0 ? _open[_open.Count - 1] : null;

        public void Open(UiScreen screen)
        {
            if (screen == null || _open.Contains(screen))
                return;
            _open.Add(screen);
            screen.Show();
            Changed?.Invoke();
        }

        public void Close(UiScreen screen)
        {
            if (!_open.Remove(screen))
                return;
            screen.Hide();
            Changed?.Invoke();
        }

        public bool Back()
        {
            UiScreen top = Top;
            if (top == null || !top.CanClose)
                return false;
            Close(top);
            return true;
        }

        public void CloseAll()
        {
            for (int i = _open.Count - 1; i >= 0; i--)
                _open[i].Hide();
            bool changed = _open.Count > 0;
            _open.Clear();
            if (changed)
                Changed?.Invoke();
        }

        public bool IsOpen(UiScreen screen) => _open.Contains(screen);
    }
}
