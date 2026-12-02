using System.Collections;
using SSW.Core.Scenes;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.App
{
    public static class SceneTransitions
    {
        public static IEnumerator FadeAndLoad(PixelUi ui, SceneLoader scenes, string sceneName, float fadeSeconds)
        {
            yield return ui.Transition.FadeOutRoutine(fadeSeconds, Color.black);
            Awaitable.Awaiter loading = scenes.LoadAsync(sceneName).GetAwaiter();
            while (!loading.IsCompleted)
            {
                yield return null;
            }

            loading.GetResult();
        }

        public static void QuitApplication()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
