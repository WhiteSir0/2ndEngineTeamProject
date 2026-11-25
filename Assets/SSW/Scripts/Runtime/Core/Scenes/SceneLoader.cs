using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SSW.Core.Scenes
{
    public sealed class SceneLoader
    {
        private const float ActivationReadyProgress = 0.9f;

        public bool IsLoading { get; private set; }

        public bool IsAvailable(string sceneName)
        {
            return Application.CanStreamedLevelBeLoaded(sceneName);
        }

        public async Awaitable LoadAsync(
            string sceneName,
            Action<float> onProgress = null,
            Func<Awaitable> beforeActivation = null)
        {
            if (IsLoading)
            {
                throw new InvalidOperationException($"Cannot load '{sceneName}' while another scene is loading.");
            }

            if (!IsAvailable(sceneName))
            {
                throw new ArgumentException($"Scene '{sceneName}' is not in the build scene list.", nameof(sceneName));
            }

            IsLoading = true;
            try
            {
                AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
                operation.allowSceneActivation = false;

                await WaitUntilReady(operation, onProgress);

                if (beforeActivation != null)
                {
                    await beforeActivation();
                }

                operation.allowSceneActivation = true;
                while (!operation.isDone)
                {
                    await Awaitable.NextFrameAsync();
                }
            }
            finally
            {
                IsLoading = false;
            }
        }

        private static async Awaitable WaitUntilReady(AsyncOperation operation, Action<float> onProgress)
        {
            float reported = -1f;
            while (true)
            {
                float progress = Mathf.Clamp01(operation.progress / ActivationReadyProgress);
                if (onProgress != null && !Mathf.Approximately(progress, reported))
                {
                    reported = progress;
                    onProgress(progress);
                }

                if (operation.progress >= ActivationReadyProgress)
                {
                    return;
                }

                await Awaitable.NextFrameAsync();
            }
        }
    }
}
