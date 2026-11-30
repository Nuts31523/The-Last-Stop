using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TheLastStop.Menu
{
    public sealed class MenuSettingRow : Button
    {
        [SerializeField] private SettingsManager settings;
        [SerializeField] private SettingsManager.Option option;
        [SerializeField] private TMP_Text value;

        public void Previous() => Change(-1);
        public void Next() => Change(1);

        public override void OnMove(AxisEventData eventData)
        {
            if (eventData.moveDir == MoveDirection.Left || eventData.moveDir == MoveDirection.Right)
            {
                Change(eventData.moveDir == MoveDirection.Left ? -1 : 1);
                eventData.Use();
                return;
            }

            base.OnMove(eventData);
        }

        public void Refresh() => value.text = settings.Read(option);

        private void Change(int direction)
        {
            if (!IsInteractable())
                return;

            EventSystem.current.SetSelectedGameObject(gameObject);
            settings.Adjust(option, direction);
        }
    }
}

