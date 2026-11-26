using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Token: 0x02000007 RID: 7
public class ScreenEffect_FisheyeZoom : MonoBehaviour
{
	// Token: 0x0600000F RID: 15 RVA: 0x00002210 File Offset: 0x00000410
	private void Awake()
	{
		if (this.volume == null)
		{
			this.volume = base.GetComponent<Volume>();
		}
		if (this.targetCamera == null)
		{
			this.targetCamera = Camera.main;
		}
		if (this.targetCamera != null && this.targetCamera.orthographic)
		{
			this.defaultOrthoSize = this.targetCamera.orthographicSize;
		}
		this.FetchOverrides();
	}

	// Token: 0x06000010 RID: 16 RVA: 0x00002284 File Offset: 0x00000484
	private void FetchOverrides()
	{
		if (this.volume != null && this.volume.profile != null)
		{
			this.volume.profile.TryGet<LensDistortion>(out this.lensDistortion);
			this.volume.profile.TryGet<ChromaticAberration>(out this.chromaticAberration);
			this.volume.profile.TryGet<ColorAdjustments>(out this.colorAdjustments);
		}
	}

	// Token: 0x06000011 RID: 17 RVA: 0x000022F7 File Offset: 0x000004F7
	[ContextMenu("Play Effect")]
	public void PlayEffect()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (this.activeRoutine != null)
		{
			base.StopCoroutine(this.activeRoutine);
		}
		this.activeRoutine = base.StartCoroutine(this.AnimateRoutine());
	}

	// Token: 0x06000012 RID: 18 RVA: 0x00002327 File Offset: 0x00000527
	private IEnumerator AnimateRoutine()
	{
		this.FetchOverrides();
		if (this.targetCamera != null && this.targetCamera.orthographic)
		{
			this.defaultOrthoSize = this.targetCamera.orthographicSize;
		}
		if (this.lensDistortion != null)
		{
			this.lensDistortion.intensity.overrideState = true;
		}
		if (this.chromaticAberration != null)
		{
			this.chromaticAberration.intensity.overrideState = true;
		}
		if (this.colorAdjustments != null)
		{
			this.colorAdjustments.saturation.overrideState = true;
		}
		float elapsed = 0f;
		while (elapsed < this.duration)
		{
			elapsed += Time.unscaledDeltaTime;
			float num = Mathf.Clamp01(elapsed / this.duration);
			float num2 = this.warpCurve.Evaluate(num);
			if (this.lensDistortion != null)
			{
				this.lensDistortion.intensity.value = Mathf.Lerp(0f, this.peakDistortion, num2);
			}
			if (this.chromaticAberration != null)
			{
				this.chromaticAberration.intensity.value = Mathf.Lerp(0f, this.peakChromaticAberration, num2);
			}
			if (this.colorAdjustments != null)
			{
				this.colorAdjustments.saturation.value = Mathf.Lerp(0f, this.peakSaturation, num2);
			}
			if (this.targetCamera != null && this.targetCamera.orthographic)
			{
				this.targetCamera.orthographicSize = Mathf.Lerp(this.defaultOrthoSize, this.defaultOrthoSize * this.zoomMultiplier, num2);
			}
			yield return null;
		}
		if (this.lensDistortion != null)
		{
			this.lensDistortion.intensity.value = 0f;
		}
		if (this.chromaticAberration != null)
		{
			this.chromaticAberration.intensity.value = 0f;
		}
		if (this.colorAdjustments != null)
		{
			this.colorAdjustments.saturation.value = 0f;
		}
		if (this.targetCamera != null && this.targetCamera.orthographic)
		{
			this.targetCamera.orthographicSize = this.defaultOrthoSize;
		}
		yield break;
	}

	// Token: 0x0400000D RID: 13
	[Header("Volume & Camera")]
	[SerializeField]
	private Volume volume;

	// Token: 0x0400000E RID: 14
	[SerializeField]
	private Camera targetCamera;

	// Token: 0x0400000F RID: 15
	[Header("Distortion Settings")]
	[Tooltip("Negative value (-0.5 to -0.9) produces the anime fish-eye pop.")]
	[SerializeField]
	private float peakDistortion = -0.75f;

	// Token: 0x04000010 RID: 16
	[Tooltip("Peak chromatic aberration color-split (0 to 1).")]
	[SerializeField]
	private float peakChromaticAberration = 1f;

	// Token: 0x04000011 RID: 17
	[Header("Color / Saturation")]
	[Tooltip("Saturation shift (-100 for black & white, +40 to +80 for vibrant anime punch).")]
	[Range(-100f, 100f)]
	[SerializeField]
	private float peakSaturation = 50f;

	// Token: 0x04000012 RID: 18
	[Header("Camera Zoom Punch")]
	[Tooltip("Multiplies orthographic size (e.g., 0.85 zooms in by 15%).")]
	[SerializeField]
	private float zoomMultiplier = 0.85f;

	// Token: 0x04000013 RID: 19
	[Header("Timing & Curve")]
	[SerializeField]
	private float duration = 0.3f;

	// Token: 0x04000014 RID: 20
	[SerializeField]
	private AnimationCurve warpCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(0.2f, 1f),
		new Keyframe(1f, 0f)
	});

	// Token: 0x04000015 RID: 21
	private LensDistortion lensDistortion;

	// Token: 0x04000016 RID: 22
	private ChromaticAberration chromaticAberration;

	// Token: 0x04000017 RID: 23
	private ColorAdjustments colorAdjustments;

	// Token: 0x04000018 RID: 24
	private Coroutine activeRoutine;

	// Token: 0x04000019 RID: 25
	private float defaultOrthoSize;
}
