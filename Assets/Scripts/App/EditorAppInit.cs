using UnityEngine;
using UnityEngine.SceneManagement;

namespace Brightrock.Game
{
#if UNITY_EDITOR
    public static class EditorAppInit
    {
        const int _bootSceneIndex = 0;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void EditorLevelRuntimeInit()
        {
            int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
            if(currentSceneIndex != _bootSceneIndex)
            {
                SceneManager.LoadScene(_bootSceneIndex);
            }
        }
    }
#endif
}
