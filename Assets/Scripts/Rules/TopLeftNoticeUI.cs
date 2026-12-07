using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TheLastStop
{
    public class TopLeftNoticeUI : MonoBehaviour
    {
        [Header("Текст (TMP или обычный UI Text)")]
        [SerializeField] private TMP_Text tmpText;
        [SerializeField] private Text legacyText;

        [Header("Контейнер рамочки и плавность")]
        [SerializeField] private GameObject noticeRoot;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private float fadeDuration = 0.35f;
        [SerializeField] private float defaultDuration = 3.5f;

        private Coroutine routine;

        private void Awake()
        {
            if (canvasGroup == null && noticeRoot != null)
                canvasGroup = noticeRoot.GetComponent<CanvasGroup>();

            SetAlpha(0f);
            SetRootActive(false);
        }

        public void ShowNotice(string message, float duration = -1f)
        {
            if (string.IsNullOrEmpty(message))
                return;

            float holdTime = duration > 0f ? duration : defaultDuration;

            if (tmpText != null) tmpText.text = message;
            if (legacyText != null) legacyText.text = message;

            if (routine != null)
                StopCoroutine(routine);

            routine = StartCoroutine(ShowRoutine(holdTime));
        }

        public void HideNotice()
        {
            if (routine != null)
            {
                StopCoroutine(routine);
                routine = null;
            }

            SetAlpha(0f);
            SetRootActive(false);
        }

        private IEnumerator ShowRoutine(float holdTime)
        {
            SetRootActive(true);
            Canvas.ForceUpdateCanvases();

            yield return FadeCanvasGroup(0f, 1f, fadeDuration);

            if (holdTime > 0f)
                yield return new WaitForSeconds(holdTime);

            yield return FadeCanvasGroup(1f, 0f, fadeDuration);

            SetRootActive(false);
            routine = null;
        }

        private IEnumerator FadeCanvasGroup(float from, float to, float time)
        {
            if (canvasGroup == null || time <= 0f)
            {
                SetAlpha(to);
                yield break;
            }

            float elapsed = 0f;
            SetAlpha(from);

            while (elapsed < time)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / time);
                SetAlpha(Mathf.Lerp(from, to, t));
                yield return null;
            }

            SetAlpha(to);
        }

        private void SetAlpha(float alpha)
        {
            if (canvasGroup != null)
                canvasGroup.alpha = alpha;
        }

        private void SetRootActive(bool active)
        {
            if (noticeRoot != null)
            {
                noticeRoot.SetActive(active);
                return;
            }

            if (tmpText != null) tmpText.gameObject.SetActive(active);
            if (legacyText != null) legacyText.gameObject.SetActive(active);
        }
    }
}