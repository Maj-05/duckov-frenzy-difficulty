using System;

namespace DeltaForceDifficulty
{
    internal static class Loc
    {
        public static bool En;

        public static string T(string zh, string en) { return En ? en : zh; }
    }

    internal static class Log
    {
        public static void Info(string msg)
        {
            try { UnityEngine.Debug.Log("[DeltaForceDifficulty] " + msg); } catch { }
        }

        public static void Error(string msg)
        {
            try { UnityEngine.Debug.LogError("[DeltaForceDifficulty] " + msg); } catch { }
        }
    }
}
