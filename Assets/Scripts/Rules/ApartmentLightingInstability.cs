using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Random = UnityEngine.Random;

namespace TheLastStop
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Volume))]
    public sealed class ApartmentLightingInstability : MonoBehaviour
    {
        [Serializable]
        private sealed class Fixture
        {
            private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");
            private static readonly Color CoolLight = new Color(0.76f, 0.82f, 0.93f);

            [SerializeField] private Light source;
            [SerializeField] private Renderer diffuser;

            private float normalIntensity;
            private Color normalColor;
            private Color normalEmission;
            private MaterialPropertyBlock originalProperties;
            private MaterialPropertyBlock animatedProperties;

            public bool IsConfigured => source != null;

            public void Capture()
            {
                normalIntensity = source.intensity;
                normalColor = source.color;

                var material = diffuser != null ? diffuser.sharedMaterial : null;
                if (material == null || !material.HasProperty(EmissionColor))
                    return;

                originalProperties = new MaterialPropertyBlock();
                animatedProperties = new MaterialPropertyBlock();
                diffuser.GetPropertyBlock(originalProperties);
                diffuser.GetPropertyBlock(animatedProperties);
                normalEmission = originalProperties.HasColor(EmissionColor)
                    ? originalProperties.GetColor(EmissionColor)
                    : material.GetColor(EmissionColor);
            }

            public void Apply(float strength, float pulseMultiplier = 1f)
            {
                if (source == null)
                    return;

                float brightness = strength > 0f ? 1f - Mathf.Lerp(0.2f, 0.4f, strength) : 1f;
                brightness *= pulseMultiplier;
                float cooling = strength * 0.45f;
                source.intensity = normalIntensity * brightness;
                source.color = Color.Lerp(normalColor, CoolLight, cooling);

                if (diffuser == null || originalProperties == null)
                    return;

                if (strength == 0f)
                {
                    diffuser.SetPropertyBlock(originalProperties.isEmpty ? null : originalProperties);
                    return;
                }

                Color emission = Color.Lerp(normalEmission, CoolLight, cooling) * brightness;
                emission.a = normalEmission.a;
                animatedProperties.SetColor(EmissionColor, emission);
                diffuser.SetPropertyBlock(animatedProperties);
            }
        }

        [SerializeField] private Fixture[] fixtures = Array.Empty<Fixture>();
        [SerializeField, Min(1f)] private float maximumInstability = 60f;

        private Volume volume;
        private VolumeProfile runtimeProfile;
        private bool ownsProfile;
        private ColorAdjustments colorAdjustments;
        private WhiteBalance whiteBalance;
        private Vignette vignette;
        private float normalSaturation;
        private float normalTemperature;
        private float normalVignette;
        private ViolationTracker tracker;
        private Coroutine flicker;
        private float strength;
        private bool started;

        private void Awake()
        {
            fixtures = Array.FindAll(fixtures, fixture => fixture != null && fixture.IsConfigured);
            foreach (Fixture fixture in fixtures)
                fixture.Capture();

            volume = GetComponent<Volume>();
            ownsProfile = !volume.HasInstantiatedProfile();
            if (ownsProfile && volume.sharedProfile == null)
                return;

            runtimeProfile = volume.profile;
            if (runtimeProfile.TryGet(out colorAdjustments))
                normalSaturation = colorAdjustments.saturation.value;
            if (runtimeProfile.TryGet(out whiteBalance))
                normalTemperature = whiteBalance.temperature.value;
            if (runtimeProfile.TryGet(out vignette))
                normalVignette = vignette.intensity.value;
        }

        private void Start()
        {
            started = true;
            Subscribe();
        }

        private void OnEnable()
        {
            if (started)
                Subscribe();
        }

        private void OnDisable()
        {
            if (tracker != null)
                tracker.OnViolationChanged -= OnViolationChanged;
            tracker = null;
            ApplyInstability(0f);
        }

        private void OnDestroy()
        {
            if (!ownsProfile || runtimeProfile == null)
                return;

            if (volume != null && volume.HasInstantiatedProfile() && volume.profile == runtimeProfile)
                volume.profile = null;

            foreach (VolumeComponent component in runtimeProfile.components)
                Destroy(component);
            Destroy(runtimeProfile);
        }

        private void Subscribe()
        {
            tracker = ViolationTracker.Instance;
            if (tracker == null)
                return;

            tracker.OnViolationChanged += OnViolationChanged;
            ApplyInstability(tracker.Instability);
        }

        private void OnViolationChanged(int _, float instability)
        {
            ApplyInstability(instability);
        }

        private void ApplyInstability(float instability)
        {
            float newStrength = Mathf.Clamp01(instability / Mathf.Max(1f, maximumInstability));
            if (strength == newStrength)
                return;

            strength = newStrength;
            foreach (Fixture fixture in fixtures)
                fixture.Apply(strength);

            if (colorAdjustments != null)
                colorAdjustments.saturation.value = normalSaturation - 25f * strength;
            if (whiteBalance != null)
                whiteBalance.temperature.value = normalTemperature - 30f * strength;
            if (vignette != null)
                vignette.intensity.value = normalVignette + 0.24f * strength;

            if (strength > 0f && fixtures.Length > 0 && flicker == null)
                flicker = StartCoroutine(Flicker());
            else if (strength == 0f && flicker != null)
            {
                StopCoroutine(flicker);
                flicker = null;
            }
        }

        private IEnumerator Flicker()
        {
            int index = Random.Range(0, fixtures.Length);
            while (true)
            {
                yield return new WaitForSeconds(Random.Range(12f, 25f));

                Fixture fixture = fixtures[index];
                fixture.Apply(strength, Random.Range(0.65f, 0.82f));
                yield return new WaitForSeconds(Random.Range(0.08f, 0.16f));
                fixture.Apply(strength);

                index = (index + 1) % fixtures.Length;
            }
        }
    }
}
