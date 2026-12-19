using UnityEngine;
using UnityEngine.SceneManagement;

namespace Blackout.World
{
    public static class Bootstrapper
    {
        private const string BootstrapSceneName = "Boot";
        private static bool _initialized = false;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            if (_initialized)
                return;

            _initialized = true;

            // Check if we're already in the Boot scene
            var activeScene = SceneManager.GetActiveScene();
            if (activeScene.name == BootstrapSceneName)
            {
                EnsureGameBootstrapExists();
                return;
            }

            // Load Boot scene additively if not already loaded
            var bootScene = SceneManager.GetSceneByName(BootstrapSceneName);
            if (!bootScene.isLoaded)
            {
                SceneManager.LoadScene(BootstrapSceneName, LoadSceneMode.Additive);
            }
            else
            {
                EnsureGameBootstrapExists();
            }
        }

        private static void EnsureGameBootstrapExists()
        {
            var bootScene = SceneManager.GetSceneByName(BootstrapSceneName);
            if (!bootScene.isLoaded)
                return;

            var rootObjects = bootScene.GetRootGameObjects();
            foreach (var obj in rootObjects)
            {
                if (obj.GetComponent<GameBootstrap>() != null)
                    return;
            }

            // Create GameBootstrap GameObject if not found
            var bootstrapObj = new GameObject("[GameBootstrap]");
            bootstrapObj.AddComponent<GameBootstrap>();
            SceneManager.MoveGameObjectToScene(bootstrapObj, bootScene);
        }
    }
}