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
        [SerializeField] private RotaryTelephone telephone;
        [SerializeField] private PhoneAndNoteScenarioController scenarioController;

        private FirstPersonController controller;
        private PlayerInteract playerInteract;
        private bool controllerWasEnabled;
        private bool interactWasEnabled;
        private bool hintWasEnabled;
        private bool isOpen;
        private bool hasTriggeredPhoneCall;
        private int openedFrame;

        private void Awake()
        {
            controller = playerCursor.GetComponent<FirstPersonController>();
            playerInteract = playerCursor.GetComponent<PlayerInteract>();
            readingView.SetActive(false);
        }

        public void Interact()
        {
            if (isOpen || !isActiveAndEnabled || !readingZone.IsAvailable)
                return;

            if (telephone && telephone.TryUse())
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
            if (telephone && !hasTriggeredPhoneCall)
            {
                hasTriggeredPhoneCall = true;
                var pageFlipClip = pageFlipSound ? pageFlipSound.clip : null;
                float pageFlipDuration = pageFlipClip ? pageFlipClip.length : 0f;
                telephone.RingAfter(pageFlipDuration + 0.15f);

                if (scenarioController)
                    scenarioController.OnNoteRead();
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