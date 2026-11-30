using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace TheLastStop.Menu
{
    public sealed class MainMenuManager : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] private CanvasGroup title;
        [SerializeField] private CanvasGroup mainPanel;
        [SerializeField] private CanvasGroup settingsPanel;
        [SerializeField] private CanvasGroup exitConfirmationPanel;
        [SerializeField, Min(.05f)] private float panelFadeSeconds = .24f;

        [Header("Navigation")]
        [SerializeField] private InputSystemUIInputModule inputModule;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button exitButton;
        [FormerlySerializedAs("settingsBackButton")]
        [SerializeField] private Button settingsInitialFocus;
        [SerializeField] private SettingsManager settingsManager;
        [SerializeField] private Button exitNoButton;
        [SerializeField] private SceneTransition sceneTransition;

        private CanvasGroup activePanel;
        private bool busy;

        private void Awake()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SetPanel(mainPanel, true);
            SetPanel(settingsPanel, false);
            SetPanel(exitConfirmationPanel, false);
            title.alpha = 1f;
            activePanel = mainPanel;
        }

        private void Update()
        {
            if (activePanel != mainPanel && inputModule.cancel.action.WasPressedThisFrame())
                Back();
        }

        public void StartNewGame()
        {
            if (busy || activePanel != mainPanel || !sceneTransition.TryStartGame())
                return;

            busy = true;
            LockInput(mainPanel);
        }

        public void OpenSettings()
        {
            if (busy || activePanel != mainPanel)
                return;

            settingsManager.Open();
            StartCoroutine(SwitchTo(settingsPanel, settingsInitialFocus));
        }

        public void AskToQuit()
        {
            if (!busy && activePanel == mainPanel)
                StartCoroutine(SwitchTo(exitConfirmationPanel, exitNoButton));
        }

        public void Back()
        {
            if (busy)
                return;

            if (activePanel == settingsPanel)
                StartCoroutine(SwitchTo(mainPanel, settingsButton));
            else if (activePanel == exitConfirmationPanel)
                StartCoroutine(SwitchTo(mainPanel, exitButton));
        }

        public void ConfirmQuit()
        {
            if (busy || activePanel != exitConfirmationPanel)
                return;

            busy = true;
            LockInput(exitConfirmationPanel);
            StartCoroutine(QuitAfterFeedback());
        }

        private IEnumerator QuitAfterFeedback()
        {
            yield return new WaitForSecondsRealtime(.18f);
#if UNITY_EDITOR
            UnityEditor.EditorApplication.ExitPlaymode();
#else
            Application.Quit();
#endif
        }

        private IEnumerator SwitchTo(CanvasGroup next, Button focus)
        {
            busy = true;
            CanvasGroup previous = activePanel;
            LockInput(previous);
            next.alpha = 0f;
            next.interactable = false;
            next.blocksRaycasts = false;
            next.gameObject.SetActive(true);

            float startingTitle = title.alpha;
            float endingTitle = next == mainPanel ? 1f : 0f;
            for (float elapsed = 0; elapsed < panelFadeSeconds; elapsed += Time.unscaledDeltaTime)
            {
                float t = elapsed / panelFadeSeconds;
                previous.alpha = 1f - Mathf.SmoothStep(0f, 1f, t * 2f);
                next.alpha = Mathf.SmoothStep(0f, 1f, (t - .5f) * 2f);
                title.alpha = Mathf.SmoothStep(startingTitle, endingTitle, t);
                yield return null;
            }

            SetPanel(previous, false);
            SetPanel(next, true);
            title.alpha = endingTitle;
            activePanel = next;
            busy = false;
            inputModule.GetComponent<EventSystem>().SetSelectedGameObject(focus.gameObject);
        }

        private void LockInput(CanvasGroup panel)
        {
            panel.interactable = false;
            panel.blocksRaycasts = false;
            inputModule.GetComponent<EventSystem>().SetSelectedGameObject(null);
        }

        private static void SetPanel(CanvasGroup panel, bool active)
        {
            panel.alpha = active ? 1f : 0f;
            panel.interactable = active;
            panel.blocksRaycasts = active;
            panel.gameObject.SetActive(active);
        }
    }
}

