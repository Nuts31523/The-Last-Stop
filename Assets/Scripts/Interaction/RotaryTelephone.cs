using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace TheLastStop
{
    [AddComponentMenu("The Last Stop/Rotary Telephone")]
    public sealed class RotaryTelephone : MonoBehaviour
    {
        [SerializeField] private AudioSource ringSound;
        [SerializeField] private AudioSource voiceSound;
        [SerializeField] private AudioClip voiceClip;
        [SerializeField] private Transform handset;
        [SerializeField] private InteractionTrigger interactionZone;
        [SerializeField] private Text actionLabel;
        [SerializeField] private PhoneAndNoteScenarioController scenarioController;

        [Header("Настройки разговора")]
        [Tooltip("Если включено, игрок не сможет положить трубку вручную, пока голос в трубке не договорит")]
        [SerializeField] private bool blockHangUpUntilVoiceEnds = false;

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
        private bool ringHasStarted;
        private bool ringEndReported;
        private bool conversationCompleted;
        private Coroutine voiceRoutine;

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
            ringHasStarted = false;
            ringEndReported = false;
            ringStart = AudioSettings.dspTime + delay;
            ringSound.PlayScheduled(ringStart);
        }

        public bool TryUse()
        {
            if (!isActiveAndEnabled || !interactionZone.IsAvailable)
                return false;

            if (handsetRaised)
            {
                if (blockHangUpUntilVoiceEnds && !conversationCompleted)
                    return true;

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
            conversationCompleted = false;
            handset.SetParent(camera.transform, true);
            handset.SetLocalPositionAndRotation(heldPosition, Quaternion.Euler(heldRotation));

            if (scenarioController)
                scenarioController.OnPhonePickedUp();

            StartConversation();
            return true;
        }

        private void StartConversation()
        {
            if (voiceRoutine != null)
                StopCoroutine(voiceRoutine);

            voiceRoutine = StartCoroutine(PlayConversationRoutine());
        }

        private IEnumerator PlayConversationRoutine()
        {
            if (voiceSound != null)
            {
                if (voiceClip != null)
                    voiceSound.clip = voiceClip;

                if (voiceSound.clip != null)
                {
                    voiceSound.Play();
                    while (voiceSound != null && voiceSound.isPlaying && handsetRaised)
                    {
                        yield return null;
                    }
                }
            }

            if (handsetRaised)
            {
                conversationCompleted = true;
                if (scenarioController)
                    scenarioController.OnPhoneConversationEnded();
            }

            voiceRoutine = null;
        }

        private void LateUpdate()
        {
            if (callScheduled && !handsetRaised && ringSound != null)
            {
                if (!ringHasStarted && AudioSettings.dspTime >= ringStart && ringSound.isPlaying)
                {
                    ringHasStarted = true;
                }
                else if (ringHasStarted && !ringEndReported && !ringSound.isPlaying)
                {
                    ringEndReported = true;
                    callScheduled = false;  
                    if (scenarioController)
                        scenarioController.OnRingFinished();
                }       
            }

            if (handsetRaised && !interactionZone.IsAvailable)
                PutDown();

            string action = defaultAction;
            if (handsetRaised)
                action = (blockHangUpUntilVoiceEnds && !conversationCompleted) ? "Слушать..." : "Положить трубку";
            else if (IsRinging)
                action = "Поднять трубку";

            if (actionLabel.text != action)
                actionLabel.text = action;
        }

        private void OnDisable()
        {
            PutDown();
            if (ringSound) ringSound.Stop();
            if (voiceSound) voiceSound.Stop();
            if (actionLabel) actionLabel.text = defaultAction;
        }

        private void PutDown()
        {
            if (!handsetRaised)
                return;

            handsetRaised = false;

            if (voiceRoutine != null)
            {
                StopCoroutine(voiceRoutine);
                voiceRoutine = null;
            }
            if (voiceSound && voiceSound.isPlaying)
                voiceSound.Stop();

            if (handset && cradle)
            {
                handset.SetParent(cradle, false);
                handset.SetLocalPositionAndRotation(cradlePosition, cradleRotation);
                handset.localScale = cradleScale;
            }

            if (scenarioController)
                scenarioController.OnPhoneHungUp();
        }
    }
}