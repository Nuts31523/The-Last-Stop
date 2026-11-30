using System;
using StarterAssets;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

namespace TheLastStop.Menu
{
    [Serializable]
    internal sealed class SettingsValues
    {
        public int master = 100, music = 70, sensitivity = 100;

        public SettingsValues Copy() => (SettingsValues)MemberwiseClone();
    }

    internal static class SettingsRuntime
    {
        private const string Preference = "TheLastStop.Settings.v1";
        private static AudioMixerGroup environmentGroup;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            SceneManager.sceneLoaded -= ConfigureScene;
            environmentGroup = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            AudioListener.volume = Read().master / 100f;
            SceneManager.sceneLoaded += ConfigureScene;
        }

        internal static SettingsValues Read()
        {
            var values = new SettingsValues();
            string saved = PlayerPrefs.GetString(Preference, "");
            if (!string.IsNullOrEmpty(saved))
                JsonUtility.FromJsonOverwrite(saved, values);
            return values;
        }

        internal static void Apply(SettingsValues values, AudioMixer mixer, AudioMixerGroup environment)
        {
            environmentGroup = environment;
            AudioListener.volume = 1f;
            SetGain(mixer, "MasterVolume", values.master);
            SetGain(mixer, "MusicVolume", values.music);
        }

        internal static void Store(SettingsValues values)
        {
            PlayerPrefs.SetString(Preference, JsonUtility.ToJson(values));
            PlayerPrefs.SetFloat(FirstPersonController.MouseSensitivityPreference, values.sensitivity / 100f);
            PlayerPrefs.Save();
        }

        private static void SetGain(AudioMixer mixer, string parameter, int percent)
        {
            float gain = Mathf.Clamp01(percent / 100f);
            mixer.SetFloat(parameter, gain <= .0001f ? -80f : Mathf.Max(-80f, 20f * Mathf.Log10(gain)));
        }

        private static void ConfigureScene(Scene scene, LoadSceneMode _)
        {
            if (!environmentGroup)
                return;

            foreach (GameObject root in scene.GetRootGameObjects())
            {
                foreach (var footsteps in root.GetComponentsInChildren<FootstepController>(true))
                {
                    var source = footsteps.GetComponent<AudioSource>();
                    if (source && !source.outputAudioMixerGroup)
                        source.outputAudioMixerGroup = environmentGroup;
                }
            }
        }
    }
}

