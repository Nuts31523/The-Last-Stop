using UnityEngine;

namespace TheLastStop
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(BoxCollider))]
    public sealed class InteriorDoor : MonoBehaviour, IInteractable
    {
        private const float ClosingSoundLeadTime = 0.3f;

        [SerializeField] private Transform hinge;
        [SerializeField] private bool startsOpen;
        [SerializeField] private float openAngle = 90f;
        [SerializeField, Min(0.01f)] private float swingDuration = 1.1f;
        [SerializeField, Min(0.1f)] private float interactionRange = 1.4f;
        [SerializeField] private AudioClip[] openingSounds;
        [SerializeField] private AudioClip[] closingSounds;

        private Quaternion closedRotation;
        private float openness;
        private bool isOpen;

        public float InteractionRange => interactionRange;

        private void Awake()
        {
            if (hinge == null)
            {
                enabled = false;
                return;
            }

            isOpen = startsOpen;
            openness = startsOpen ? 1f : 0f;
            closedRotation = startsOpen
                ? hinge.localRotation * Quaternion.AngleAxis(-openAngle, Vector3.up)
                : hinge.localRotation;
        }

        public void Interact()
        {
            if (!isActiveAndEnabled || openness != (isOpen ? 1f : 0f))
                return;

            isOpen = !isOpen;
            if (isOpen)
                PlayRandomSound(openingSounds);
        }

        private void Update()
        {
            float target = isOpen ? 1f : 0f;
            if (openness == target)
                return;

            float previousOpenness = openness;
            openness = Mathf.MoveTowards(previousOpenness, target, Time.deltaTime / swingDuration);
            float angle = openAngle * Mathf.SmoothStep(0f, 1f, openness);
            hinge.localRotation = closedRotation * Quaternion.AngleAxis(angle, Vector3.up);

            // The recording includes a short lead-in before the door hits the frame.
            float closingSoundPoint = Mathf.Min(1f, ClosingSoundLeadTime / swingDuration);
            if (!isOpen && previousOpenness >= closingSoundPoint && openness < closingSoundPoint)
                PlayRandomSound(closingSounds);
        }

        private void PlayRandomSound(AudioClip[] sounds)
        {
            if (sounds == null || sounds.Length == 0)
                return;

            AudioClip sound = sounds[Random.Range(0, sounds.Length)];
            if (sound != null)
                AudioSource.PlayClipAtPoint(sound, transform.position, 0.65f);
        }
    }
}
