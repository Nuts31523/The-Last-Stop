using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace TheLastStop
{
    public class PhoneAndNoteScenarioController : MonoBehaviour
    {
        [Header("UI уведомления слева сверху")]
        [SerializeField] private TopLeftNoticeUI topLeftNotice;
        [SerializeField] private string goodBoyMessage = "Молодец";
        [SerializeField] private string followUpMessage = "Так и держи. Не подходи к аппарату.";
        [SerializeField] private float secondMessageDelay = 2.0f;
        [SerializeField] private float noticeDuration = 3.5f;

        [SerializeField] private string disobeyedMessage = "Ты не послушал...";

        [Header("Настройки задержки после окончания звонка")]
        [SerializeField] private float delayAfterRingEnds = 0.25f;
        [SerializeField] private UnityEvent onGoodBoyExtraAction;

        [Header("Ветка нарушения (поднял трубку, дослушал и положил)")]
        [SerializeField] private AudioSource footstepsBehindSource;
        [SerializeField] private AudioClip footstepsBehindClip;
        [SerializeField] private CorridorPhotoController corridorPhoto;
        [SerializeField] private float instabilityGain = 20f;

        private bool noteWasRead;
        private bool scriptLocked;
        private bool goodBoyCompleted;

        private bool phoneWasPickedUp;
        private bool conversationFinished;
        private bool violationTriggered;

        public void OnNoteRead()
        {
            if (scriptLocked) return;
            noteWasRead = true;
        }

        public void OnRingFinished()
        {
            Debug.Log($"[Scenario] OnRingFinished: noteWasRead={noteWasRead}, phoneWasPickedUp={phoneWasPickedUp}, scriptLocked={scriptLocked}, goodBoyCompleted={goodBoyCompleted}");
            if (scriptLocked || goodBoyCompleted || !noteWasRead || phoneWasPickedUp)
                return;

            StartCoroutine(CompleteGoodBoyRoutine());
        }

        private IEnumerator CompleteGoodBoyRoutine()
        {
            if (delayAfterRingEnds > 0f)
                yield return new WaitForSeconds(delayAfterRingEnds);

            if (scriptLocked || goodBoyCompleted || phoneWasPickedUp)
                yield break;

            goodBoyCompleted = true;
            scriptLocked = true; // Блокируем скрипт от повторного срабатывания

            topLeftNotice?.ShowNotice(goodBoyMessage, noticeDuration);

            if (!string.IsNullOrEmpty(followUpMessage))
            {
                if (secondMessageDelay > 0f)
                    yield return new WaitForSeconds(secondMessageDelay);

                topLeftNotice?.ShowNotice(followUpMessage, noticeDuration);
            }

            onGoodBoyExtraAction?.Invoke();
        }

        public void OnPhonePickedUp()
        {
            phoneWasPickedUp = true;
        }

        public void OnPhoneConversationEnded()
        {
            conversationFinished = true;
        }

        public void OnPhoneHungUp()
        {
            if (violationTriggered) return;
            if (!phoneWasPickedUp || !conversationFinished) return;

            violationTriggered = true;
            scriptLocked = true;

            // 1. Счётчик нарушений на всю игру и рост нестабильности
            ViolationTracker.Instance?.RecordViolation(instabilityGain);

            // 2. Шаги сзади
            if (footstepsBehindSource != null)
            {
                if (footstepsBehindClip != null)
                    footstepsBehindSource.clip = footstepsBehindClip;

                footstepsBehindSource.Play();
            }

            // 3. Текст слева сверху о том, что не послушал
            topLeftNotice?.ShowNotice(disobeyedMessage, noticeDuration);

            // 4. Изменение фотографии в коридоре
            corridorPhoto?.ChangePhoto();
        }
    }
}