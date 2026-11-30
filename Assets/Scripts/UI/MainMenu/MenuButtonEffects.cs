using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TheLastStop.Menu
{
    [RequireComponent(typeof(Button))]
    public sealed class MenuButtonEffects : MonoBehaviour, ISelectHandler, IDeselectHandler,
        IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private TMP_Text label;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip navigateClip;
        [SerializeField] private AudioClip confirmClip;

        [Header("Text")]
        [SerializeField] private Color idleColor = new(.71f, .67f, .60f);
        [SerializeField] private Color focusedColor = new(.80f, .76f, .69f);
        [SerializeField] private Color pressedColor = new(.83f, .48f, .36f);
        [SerializeField] private Color disabledColor = new(.47f, .44f, .40f);

        private Button button;
        private bool focused;
        private bool pointerDown;
        private float enabledAt;
        private float flashUntil;

        private void Awake()
        {
            button = GetComponent<Button>();
        }

        private void OnEnable()
        {
            enabledAt = Time.unscaledTime;
            focused = EventSystem.current && EventSystem.current.currentSelectedGameObject == gameObject;
            button.onClick.AddListener(Confirm);
        }

        private void OnDisable()
        {
            button.onClick.RemoveListener(Confirm);
            focused = false;
            pointerDown = false;
            flashUntil = 0f;
        }

        private void Update()
        {
            bool available = button.IsInteractable();
            bool highlight = available && focused;
            bool press = pointerDown || Time.unscaledTime < flashUntil;
            label.color = !available ? disabledColor : press ? pressedColor : highlight ? focusedColor : idleColor;
        }

        public void OnPointerEnter(PointerEventData _)
        {
            if (button.IsInteractable() && EventSystem.current)
                EventSystem.current.SetSelectedGameObject(gameObject);
        }

        public void OnPointerExit(PointerEventData _) => pointerDown = false;

        public void OnPointerDown(PointerEventData eventData)
        {
            pointerDown = eventData.button == PointerEventData.InputButton.Left && button.IsInteractable();
        }

        public void OnPointerUp(PointerEventData _) => pointerDown = false;

        public void OnSelect(BaseEventData _)
        {
            focused = true;
            if (button.IsInteractable() && Time.unscaledTime - enabledAt > .14f)
                Play(navigateClip, .68f);
        }

        public void OnDeselect(BaseEventData _)
        {
            focused = false;
            pointerDown = false;
        }

        private void Confirm()
        {
            flashUntil = Time.unscaledTime + .16f;
            Play(confirmClip, 1f);
        }

        private void Play(AudioClip clip, float volume)
        {
            if (audioSource && clip)
                audioSource.PlayOneShot(clip, volume);
        }
    }
}

