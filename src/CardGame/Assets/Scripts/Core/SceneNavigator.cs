using System.Collections;
using UnityEngine.SceneManagement;

namespace MIDIFrogs.CardGame.Assets.Scripts.Core
{
    public static class SceneNavigator
    {
        public static void LoadScene(SceneReference scene)
        {
            if (SceneManager.GetActiveScene().name == scene.sceneName)
                return;
            ReloadScene(scene.sceneName);
        }

        public static void ReloadScene(SceneReference scene) => ReloadScene(scene.sceneName);

        public static void ReloadScene(string sceneName) => SceneManager.LoadScene(sceneName);

        public static IEnumerator BeginLoadScene(SceneReference scene)
        {
            if (SceneManager.GetActiveScene().name == scene.sceneName)
                yield break;

            yield return BeginReloadScene(scene.sceneName);
        }

        public static IEnumerator BeginReloadScene(SceneReference scene)
        {
            yield return BeginReloadScene(scene.sceneName);
        }

        public static IEnumerator BeginReloadScene(string scene)
        {
            var operation = SceneManager.LoadSceneAsync(scene);

            while (!operation.isDone)
            {
                yield return null;
            }
        }
    }
}
