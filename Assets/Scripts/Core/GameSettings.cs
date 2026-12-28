using UnityEngine;

namespace VarOyr
{
    public static class GameSettings
    {
        public const int TargetFrameRate = 60;
        public const float DefaultLookSensitivity = 1.0f;

        public static float LookSensitivity
        {
            get => PlayerPrefs.GetFloat("look_sensitivity", DefaultLookSensitivity);
            set => PlayerPrefs.SetFloat("look_sensitivity", Mathf.Clamp(value, 0.1f, 5f));
        }

        public static bool InvertLook
        {
            get => PlayerPrefs.GetInt("invert_look", 0) == 1;
            set => PlayerPrefs.SetInt("invert_look", value ? 1 : 0);
        }
    }
}
