using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheLastStop.Menu
{
    public sealed class SceneTransition : MonoBehaviour
    {
        [SerializeField] private string gameplayScene = "Stairwell";
        [SerializeField] private CanvasGroup fadeOverlay;
        [SerializeField, Min(.1f)] private float fadeSeconds = .85f;
        [SerializeField] private AudioSource[] audioSourcesToFade;

        [Header("Loading screen")]
        [SerializeField] private GameObject loadingScreen;
        [SerializeField] private TMP_Text percentText;
        [SerializeField, Min(.1f)] private float minLoadDuration = 3.5f;
        [SerializeField] private bool enableFlicker = true;
        [SerializeField, Min(0f)] private float shakeIntensity = 1.5f;

        private AsyncOperation sceneLoad;

        public bool TryStartGame()
        {
            if (sceneLoad != null)
                return false;

            if (!Application.CanStreamedLevelBeLoaded(gameplayScene))
            {
                Debug.LogError($"Gameplay scene '{gameplayScene}' is missing from the Build Profile.", this);
                return false;
            }

            sceneLoad = SceneManager.LoadSceneAsync(gameplayScene, LoadSceneMode.Single);
            if (sceneLoad == null)
                return false;

            sceneLoad.allowSceneActivation = false;
            StartCoroutine(FadeAndLoad());
            return true;
        }

        private IEnumerator FadeAndLoad()
        {
            fadeOverlay.blocksRaycasts = true;
            float[] initialVolumes = new float[audioSourcesToFade.Length];
            for (int i = 0; i < initialVolumes.Length; i++)
                if (audioSourcesToFade[i])
                    initialVolumes[i] = audioSourcesToFade[i].volume;

            for (float elapsed = 0; elapsed < fadeSeconds; elapsed += Time.unscaledDeltaTime)
            {
                ApplyFade(Mathf.SmoothStep(0f, 1f, elapsed / fadeSeconds), initialVolumes);
                yield return null;
            }

            ApplyFade(1f, initialVolumes);
            if (loadingScreen && percentText)
                yield return ShowLoadingProgress();

            sceneLoad.allowSceneActivation = true;
        }

        private IEnumerator ShowLoadingProgress()
        {
            Vector2 rest = percentText.rectTransform.anchoredPosition;
            percentText.text = "0%";
            loadingScreen.SetActive(true);
            yield return null;

            float elapsed = 0f;
            int displayed = 0;
            while (sceneLoad.progress < .9f || elapsed < minLoadDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float sceneProgress = Mathf.Clamp01(sceneLoad.progress / .9f);
                float timeProgress = Mathf.Clamp01(elapsed / minLoadDuration);
                int percent = Mathf.Min(99, Mathf.FloorToInt(Mathf.Min(sceneProgress, timeProgress) * 100f));
                if (percent != displayed)
                {
                    percentText.text = $"{percent}%";
                    displayed = percent;
                }

                if (enableFlicker)
                {
                    float noise = Mathf.PerlinNoise(Time.unscaledTime * 18f, .5f);
                    percentText.color = ProgressColor(percent, Mathf.Lerp(.45f, 1f, noise));
                    percentText.rectTransform.anchoredPosition = rest + Random.insideUnitCircle * shakeIntensity;
                }

                yield return null;
            }

            percentText.text = "100%";
            percentText.rectTransform.anchoredPosition = rest;
            if (enableFlicker)
                percentText.color = ProgressColor(100, 1f);
            yield return new WaitForSecondsRealtime(.25f);
        }

        private static Color ProgressColor(int percent, float alpha) => percent >= 85
            ? new Color(.68f, .16f, .16f, alpha)
            : new Color(.78f, .78f, .78f, alpha);

        private void ApplyFade(float alpha, float[] initialVolumes)
        {
            fadeOverlay.alpha = alpha;
            for (int i = 0; i < initialVolumes.Length; i++)
                if (audioSourcesToFade[i])
                    audioSourcesToFade[i].volume = initialVolumes[i] * (1f - alpha);
        }

        private void OnDisable()
        {
            if (sceneLoad != null && !sceneLoad.isDone)
                sceneLoad.allowSceneActivation = true;
        }
    }
}

