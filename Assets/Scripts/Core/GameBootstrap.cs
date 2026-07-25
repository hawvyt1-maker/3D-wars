using UnityEngine;

namespace LastWarRunner
{
    public static class GameBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AutoStart()
        {
            LevelBuilder.BuildIfNeeded();
        }
    }
}
