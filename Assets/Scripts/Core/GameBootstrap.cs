using UnityEngine;

namespace VarOyr
{
    /// <summary>
    /// Minimal runtime bootstrap. Attach to a scene object in the first playable scene.
    /// </summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        private void Awake()
        {
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            Debug.Log("VAR OYR runtime initialized.");
            PrototypeBootstrap.Launch();
        }
    }
}
