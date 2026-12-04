using System;
using System.Collections;
using UnityEngine;

namespace ChaosTower.Platform.Simulation
{
    // Plays a simulated ad: waits in real time (the game is paused meanwhile), then answers. Created once by
    // EditorPlatformService. A scene object: a login restarts the scene, and an answer pending then is dropped.
    public sealed class AdSimulationRunner : MonoBehaviour
    {
        public static AdSimulationRunner Create()
        {
            var go = new GameObject("AdSimulation");
            return go.AddComponent<AdSimulationRunner>();
        }

        public void After(float seconds, Action done) => StartCoroutine(Wait(seconds, done));

        private static IEnumerator Wait(float seconds, Action done)
        {
            yield return new WaitForSecondsRealtime(seconds);
            done?.Invoke();
        }
    }
}
