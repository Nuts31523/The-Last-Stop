using UnityEngine;
using UnityEngine.UI;

namespace TheLastStop
{
    [AddComponentMenu("The Last Stop/Rotary Telephone")]
    public sealed class RotaryTelephone : MonoBehaviour
    {
        [SerializeField] private AudioSource ringSound;
        [SerializeField] private Transform handset;
        [SerializeField] private InteractionTrigger interactionZone;
        [SerializeField] private Text actionLabel;
        [SerializeField] private Vector3 heldPosition = new Vector3(0.20f, -0.15f, 0.52f);
        [SerializeField] private Vector3 heldRotation = new Vector3(12f, -18f, 55f);

        private Transform cradle;
        private Vector3 cradlePosition;
        private Quaternion cradleRotation;
        private Vector3 cradleScale;
        private string defaultAction;
        private double ringStart;
        private bool callScheduled;
        private bool handsetRaised;

        private bool IsRinging => callScheduled && AudioSettings.dspTime >= ringStart && ringSound.isPlaying;

        private void Awake()
        {
            cradle = handset.parent;
            cradlePosition = handset.localPosition;
            cradleRotation = handset.localRotation;
            cradleScale = handset.localScale;
            defaultAction = actionLabel.text;
        }

        public void RingAfter(float delay)
        {
            if (callScheduled || !isActiveAndEnabled)
                return;

            callScheduled = true;
            ringStart = AudioSettings.dspTime + delay;
            ringSound.PlayScheduled(ringStart);
        }

        public bool TryUse()
        {
            if (!isActiveAndEnabled || !interactionZone.IsAvailable)
                return false;

            if (handsetRaised)
            {
                PutDown();
                return true;
            }

            if (!IsRinging)
                return false;

            var camera = Camera.main;
            if (!camera)
                return false;

            ringSound.Stop();
            handsetRaised = true;
            handset.SetParent(camera.transform, true);
            handset.SetLocalPositionAndRotation(heldPosition, Quaternion.Euler(heldRotation));
            return true;
        }

        private void LateUpdate()
        {
            if (handsetRaised && !interactionZone.IsAvailable)
                PutDown();

            string action = defaultAction;
            if (handsetRaised)
                action = "Положить трубку";
            else if (IsRinging)
                action = "Поднять трубку";

            if (actionLabel.text != action)
                actionLabel.text = action;
        }

        private void OnDisable()
        {
            PutDown();
            if (ringSound) ringSound.Stop();
            if (actionLabel) actionLabel.text = defaultAction;
        }

        private void PutDown()
        {
            if (!handsetRaised)
                return;

            handsetRaised = false;
            if (!handset || !cradle)
                return;

            handset.SetParent(cradle, false);
            handset.SetLocalPositionAndRotation(cradlePosition, cradleRotation);
            handset.localScale = cradleScale;
        }
    }
}
