using System;

namespace DeltaForceDifficulty
{
    /// <summary>输入兼容：优先新 Input System，回退旧 Input。</summary>
    internal static class InputCompat
    {
        public static bool Pressed(string keyName)
        {
            if (string.IsNullOrEmpty(keyName)) return false;

            try
            {
                UnityEngine.InputSystem.Keyboard kb = UnityEngine.InputSystem.Keyboard.current;
                if (kb != null)
                {
                    UnityEngine.InputSystem.Key k;
                    if (Enum.TryParse<UnityEngine.InputSystem.Key>(keyName, true, out k) && k != UnityEngine.InputSystem.Key.None)
                        return kb[k].wasPressedThisFrame;
                }
            }
            catch { }

            try
            {
                UnityEngine.KeyCode kc;
                if (Enum.TryParse<UnityEngine.KeyCode>(keyName, true, out kc))
                    return UnityEngine.Input.GetKeyDown(kc);
            }
            catch { }

            return false;
        }
    }
}
