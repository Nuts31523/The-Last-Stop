using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TheLastStop
{
    [AddComponentMenu("The Last Stop/Note Reader")]
    public sealed class NoteReader : MonoBehaviour
    {
        [SerializeField] private GameObject readingView;
        [SerializeField] private InteractionTrigger readingZone;
        [SerializeField] private InteractionHint readingHint;
        [SerializeField] private FirstPersonCursor playerCursor;
        [SerializeField] private AudioSource pageFlipSound;
        [SerializeField] private AudioSource firstReadSound;

        private FirstPersonController controller;
        private PlayerInteract playerInteract;
        private bool controllerWasEnabled;
        private bool interactWasEnabled;
        private bool hintWasEnabled;
        private bool isOpen;
        private bool firstReadSoundScheduled;
        private int openedFrame;

        private void Awake()
        {
            controller = playerCursor.GetComponent<FirstPersonController>();
            playerInteract = playerCursor.GetComponent<PlayerInteract>();
            readingView.SetActive(false);
        }

        public void Open()
        {
            if (isOpen || !isActiveAndEnabled || !readingZone.IsAvailable)
                return;

            isOpen = true;
            openedFrame = Time.frameCount;
            controllerWasEnabled = controller.enabled;
            interactWasEnabled = playerInteract.enabled;
            hintWasEnabled = readingHint.enabled;
            controller.enabled = false;
            playerInteract.enabled = false;
            playerCursor.SetGameplaySuspended(true);
            readingHint.enabled = false;
            readingView.SetActive(true);
            if (pageFlipSound) pageFlipSound.Play();
            if (firstReadSound && !firstReadSoundScheduled)
            {
                var pageFlipClip = pageFlipSound ? pageFlipSound.clip : null;
                float pageFlipDuration = pageFlipClip ? pageFlipClip.length : 0f;
                firstReadSound.PlayDelayed(pageFlipDuration + 0.15f);
                firstReadSoundScheduled = true;
            }
        }

        private void LateUpdate()
        {
            var keyboard = Keyboard.current;
            if (isOpen && Time.frameCount != openedFrame && keyboard != null &&
                (keyboard.eKey.wasPressedThisFrame || keyboard.escapeKey.wasPressedThisFrame))
            {
                Close();
                if (pageFlipSound) pageFlipSound.Play();
            }
        }

        private void OnDisable() => Close();

        private void Close()
        {
            if (!isOpen)
                return;

            isOpen = false;
            if (readingView) readingView.SetActive(false);
            if (controller) controller.enabled = controllerWasEnabled;
            if (playerInteract) playerInteract.enabled = interactWasEnabled;
            if (playerCursor) playerCursor.SetGameplaySuspended(false);
            if (readingHint) readingHint.enabled = hintWasEnabled;
        }
    }
}
