using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace TheLastStop.Menu
{
    public sealed class SettingsManager : MonoBehaviour
    {
        public enum Option
        {
            // Preserve the IDs of existing scene rows.
            Master = 5, Music = 6, Sensitivity = 9
        }

        [SerializeField] private CanvasGroup[] categories;
        [SerializeField] private Button[] tabs;
        [SerializeField] private Graphic[] tabIndicators;
        [SerializeField] private MenuSettingRow[] rows;
        [SerializeField] private Button[] footer;
        [SerializeField] private TMP_Text feedback;
        [SerializeField] private AudioMixer mixer;
        [SerializeField] private AudioMixerGroup environmentGroup;

        private SettingsValues current;
        private SettingsValues pending;

        private void Awake()
        {
            current = SettingsRuntime.Read();
            pending = current.Copy();
        }

        private void Start()
        {
            SettingsRuntime.Apply(current, mixer, environmentGroup);
        }

        public void Open()
        {
            pending = current.Copy();
            feedback.text = "";
            ShowCategory(0);
        }

        public void ShowCategory(int index)
        {
            for (int i = 0; i < categories.Length; i++)
            {
                categories[i].gameObject.SetActive(i == index);
                tabIndicators[i].enabled = i == index;
            }

            var visibleRows = rows.Where(row => row.transform.parent == categories[index].transform).ToArray();
            foreach (Button tab in tabs)
            {
                var nav = tab.navigation;
                nav.selectOnDown = visibleRows[0];
                tab.navigation = nav;
            }
            foreach (Button button in footer)
            {
                var nav = button.navigation;
                nav.selectOnUp = visibleRows[^1];
                button.navigation = nav;
            }

            Refresh();
        }

        public void Apply()
        {
            current = pending.Copy();
            SettingsRuntime.Apply(current, mixer, environmentGroup);
            SettingsRuntime.Store(current);
            feedback.text = "Настройки сохранены";
        }

        public void ResetSettings()
        {
            pending = new SettingsValues();
            feedback.text = "Нажмите Применить";
            Refresh();
        }

        public void Adjust(Option option, int direction)
        {
            switch (option)
            {
                case Option.Master: pending.master = Step(pending.master, direction); break;
                case Option.Music: pending.music = Step(pending.music, direction); break;
                case Option.Sensitivity: pending.sensitivity = Step(pending.sensitivity, direction, 25, 250); break;
            }

            feedback.text = "";
            Refresh();
        }

        public string Read(Option option) => option switch
        {
            Option.Master => Percent(pending.master),
            Option.Music => Percent(pending.music),
            Option.Sensitivity => Percent(pending.sensitivity),
            _ => ""
        };

        private void Refresh()
        {
            foreach (var row in rows)
                row.Refresh();
        }

        private static string Percent(int value) => $"{value}%";
        private static int Step(int value, int direction, int min = 0, int max = 100) =>
            Mathf.Clamp(value + 5 * direction, min, max);
    }
}

