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
            Screen.orientation = ScreenOrientation.LandscapeLeft;
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;
            Debug.Log("VAR OYR runtime initialized.");
            PrototypeBootstrap.Launch();
        }
    }
}
