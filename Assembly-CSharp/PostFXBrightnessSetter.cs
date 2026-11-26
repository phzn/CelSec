using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using WorkflowSO;

// Token: 0x02000170 RID: 368
[ExecuteAlways]
public class PostFXBrightnessSetter : MonoBehaviour
{
	// Token: 0x060009AC RID: 2476 RVA: 0x00027924 File Offset: 0x00025B24
	private void OnEnable()
	{
		this._volume = base.GetComponent<Volume>();
		if (this._volume != null && this._volume.profile != null && !this._volume.profile.TryGet<ColorAdjustments>(out this._colorAdjustments))
		{
			this._colorAdjustments = this._volume.profile.Add<ColorAdjustments>(true);
		}
	}

	// Token: 0x060009AD RID: 2477 RVA: 0x00027990 File Offset: 0x00025B90
	private void Update()
	{
		if (this._colorAdjustments != null && this.brightnessData != null)
		{
			this._colorAdjustments.postExposure.overrideState = true;
			this._colorAdjustments.postExposure.value = this.brightnessData.value;
		}
	}

	// Token: 0x060009AE RID: 2478 RVA: 0x000279E5 File Offset: 0x00025BE5
	private void OnDisable()
	{
		this._colorAdjustments = null;
	}

	// Token: 0x0400083B RID: 2107
	[Header("Data Reference")]
	public FloatSO brightnessData;

	// Token: 0x0400083C RID: 2108
	private Volume _volume;

	// Token: 0x0400083D RID: 2109
	private ColorAdjustments _colorAdjustments;
}
