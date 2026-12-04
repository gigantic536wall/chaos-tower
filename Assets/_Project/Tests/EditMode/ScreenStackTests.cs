using ChaosTower.UI;
using ChaosTower.UI.Screens;
using NUnit.Framework;
using UnityEngine;

namespace ChaosTower.Tests.EditMode
{
    public sealed class ScreenStackTests
    {
        private sealed class TestScreen : UiScreen
        {
            public bool Closable = true;
            public override bool CanClose => Closable;
        }

        private GameObject _root;

        [SetUp]
        public void SetUp() => _root = new GameObject("Screens");

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_root);

        [Test]
        public void Open_ShowsOnTop_BackClosesTheTop()
        {
            var stack = new ScreenStack();
            TestScreen pause = Create("Pause");
            TestScreen settings = Create("Settings");

            stack.Open(pause);
            stack.Open(settings);
            Assert.That(stack.Top, Is.SameAs(settings));
            Assert.That(settings.IsOpen && pause.IsOpen, Is.True);

            Assert.That(stack.Back(), Is.True);
            Assert.That(settings.IsOpen, Is.False);
            Assert.That(stack.Top, Is.SameAs(pause));
        }

        [Test]
        public void Back_KeepsAScreenThatCannotClose()
        {
            var stack = new ScreenStack();
            TestScreen screen = Create("Locked");
            screen.Closable = false;
            stack.Open(screen);

            Assert.That(stack.Back(), Is.False);
            Assert.That(screen.IsOpen, Is.True);
        }

        [Test]
        public void CloseAll_HidesEverything_AndNotifiesOnce()
        {
            var stack = new ScreenStack();
            int changes = 0;
            stack.Open(Create("A"));
            stack.Open(Create("B"));
            stack.Changed += () => changes++;

            stack.CloseAll();
            Assert.That(stack.Count, Is.EqualTo(0));
            Assert.That(changes, Is.EqualTo(1));
        }

        [Test]
        public void OpeningTwice_DoesNotDuplicate()
        {
            var stack = new ScreenStack();
            TestScreen screen = Create("A");
            stack.Open(screen);
            stack.Open(screen);
            Assert.That(stack.Count, Is.EqualTo(1));
        }

        private TestScreen Create(string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(_root.transform);
            go.SetActive(false);
            return go.AddComponent<TestScreen>();
        }
    }
}
