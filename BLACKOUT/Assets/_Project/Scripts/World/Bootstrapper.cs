using UnityEngine;
namespace Blackout.World
{
    internal static class Bootstrapper
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            if (Object.FindAnyObjectByType<GameBootstrap>()) return;
            var root = new GameObject("[GameBootstrap]");
            Object.DontDestroyOnLoad(root);
            root.AddComponent<GameBootstrap>();
        }
    }
}
