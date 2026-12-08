using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[VolumeComponentMenu("Post-processing/PSX Pixelization")]
[VolumeRequiresRendererFeatures(typeof(PSXPixelizationFeature))]
[SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
public class PSXPixelizationVolume : VolumeComponent, IPostProcessComponent
{
    [Tooltip("Enable the PSX pixelization effect.")]
    public BoolParameter enabled = new BoolParameter(false, overrideState: true);

    [Tooltip("Fraction of the camera resolution used for pixelization.")]
    public ClampedFloatParameter renderScale = new ClampedFloatParameter(1f, 0.1f, 1f);

    [Tooltip("Color depth in bits per channel. Lower = more PSX color banding.")]
    public ClampedIntParameter colorDepth = new ClampedIntParameter(32, 2, 32);

    public bool IsActive() => enabled.value && (renderScale.value < 1f || colorDepth.value < 32);
}
