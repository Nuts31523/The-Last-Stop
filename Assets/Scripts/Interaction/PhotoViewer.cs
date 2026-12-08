using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TheLastStop
{
    [AddComponentMenu("The Last Stop/Photo Viewer")]
    public sealed class PhotoViewer : MonoBehaviour
    {
        [SerializeField] private FirstPersonCursor playerCursor;
        [SerializeField] private GameObject interactionHint;
        [SerializeField] private GameObject closeUp;
        [SerializeField] private RawImage photograph;
        [SerializeField, Min(.1f)] private float interactionRange = 1.65f;

        private FirstPersonController controller;
        private PlayerInteract playerInteract;
        private PlayerInput playerInput;
        private MeshRenderer liftedPrint;
        private bool isOpen;
        private int openedFrame;

        private void Awake()
        {
            controller = playerCursor.GetComponent<FirstPersonController>();
            playerInteract = playerCursor.GetComponent<PlayerInteract>();
            playerInput = playerCursor.GetComponent<PlayerInput>();
            interactionHint.SetActive(false);
            closeUp.SetActive(false);
        }

        public void Inspect(InspectablePhoto photo)
        {
            if (isOpen || !photo || FocusedPhoto() != photo)
                return;

            liftedPrint = photo.GetComponent<MeshRenderer>();
            photograph.texture = photo.Photograph;
            isOpen = true;
            openedFrame = Time.frameCount;
            interactionHint.SetActive(false);
            liftedPrint.enabled = false;
            controller.enabled = false;
            playerInteract.enabled = false;
            playerCursor.SetGameplaySuspended(true);
            closeUp.SetActive(true);
        }

        private void LateUpdate()
        {
            if (!isOpen)
            {
                bool showHint = FocusedPhoto() != null;
                if (interactionHint.activeSelf != showHint)
                    interactionHint.SetActive(showHint);
                return;
            }

            var keyboard = Keyboard.current;
            if (Time.frameCount != openedFrame && keyboard != null &&
                (keyboard.eKey.wasPressedThisFrame || keyboard.escapeKey.wasPressedThisFrame))
                Close();
        }

        private InspectablePhoto FocusedPhoto()
        {
            if (!isActiveAndEnabled || !controller.isActiveAndEnabled ||
                !playerInteract.isActiveAndEnabled || !playerInput.isActiveAndEnabled || !playerInput.inputIsActive)
                return null;

            var camera = Camera.main;
            if (!camera || !Physics.Raycast(camera.transform.position, camera.transform.forward,
                out RaycastHit hit, interactionRange))
                return null;

            if (!hit.collider.TryGetComponent(out InspectablePhoto photo) || !photo.isActiveAndEnabled ||
                !photo.Photograph || !photo.GetComponent<MeshRenderer>().enabled)
                return null;

            return photo;
        }

        private void OnDisable()
        {
            Close();
            if (interactionHint) interactionHint.SetActive(false);
        }

        private void Close()
        {
            if (!isOpen)
                return;

            isOpen = false;
            if (closeUp) closeUp.SetActive(false);
            if (photograph) photograph.texture = null;
            if (liftedPrint) liftedPrint.enabled = true;
            liftedPrint = null;
            if (controller) controller.enabled = true;
            if (playerInteract) playerInteract.enabled = true;
            if (playerCursor) playerCursor.SetGameplaySuspended(false);
        }
    }
}
