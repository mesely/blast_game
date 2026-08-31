using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlastGame.Core
{
    public sealed class SceneLoader : MonoBehaviour
    {
        public const string MainSceneName = "MainScene";
        public const string LevelSceneName = "LevelScene";

        [SerializeField] private CanvasGroup _fadeGroup;
        [SerializeField] private float _fadeDuration = 0.20f;

        private bool _isLoading;

        public bool IsLoading => _isLoading;

        public void Load(string sceneName)
        {
            if (_isLoading) return;
            StartCoroutine(LoadRoutine(sceneName));
        }

        private IEnumerator LoadRoutine(string sceneName)
        {
            _isLoading = true;

            yield return Fade(0f, 1f);

            AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            operation.allowSceneActivation = false;
            while (operation.progress < 0.9f) yield return null;
            operation.allowSceneActivation = true;
            while (!operation.isDone) yield return null;

            yield return Fade(1f, 0f);

            _isLoading = false;
        }

        private IEnumerator Fade(float from, float to)
        {
            if (_fadeGroup == null) yield break;

            _fadeGroup.blocksRaycasts = true;
            float elapsed = 0f;
            while (elapsed < _fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                _fadeGroup.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(elapsed / _fadeDuration));
                yield return null;
            }

            _fadeGroup.alpha = to;
            _fadeGroup.blocksRaycasts = to > 0.5f;
        }
    }
}
