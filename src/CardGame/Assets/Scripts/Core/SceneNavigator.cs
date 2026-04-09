using System.Collections;
using UnityEngine.SceneManagement;

namespace MIDIFrogs.CardGame.Assets.Scripts.Core
{
    public static class SceneNavigator
    {
        public static IEnumerator BeginLoadScene(SceneReference scene)
        {
            if (SceneManager.GetActiveScene().name == scene.sceneName)
                yield break;
            yield return SceneManager.LoadSceneAsync(scene.sceneName);
        }
    }
}
