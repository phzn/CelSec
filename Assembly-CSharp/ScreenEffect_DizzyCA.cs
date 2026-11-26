using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

// Token: 0x020000F3 RID: 243
public class ScreenEffect_DizzyCA : MonoBehaviour
{
	// Token: 0x060006D3 RID: 1747 RVA: 0x0001E8D8 File Offset: 0x0001CAD8
	public void PlayEffect()
	{
		if (this._material == null)
		{
			return;
		}
		Tween tween = this._tween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		this._material.SetFloat(ScreenEffect_DizzyCA.AmountId, this._amount);
		this._tween = DOTween.To(() => this._progress, delegate(float x)
		{
			this._progress = x;
			this._material.SetFloat(ScreenEffect_DizzyCA.StrengthId, 1f - x);
			this._material.SetFloat(ScreenEffect_DizzyCA.AngleId, x * this._turns * 3.1415927f * 2f);
		}, 1f, this._duration).From(0f, true, false).SetEase(this._ease)
			.OnComplete(delegate
			{
				this._material.SetFloat(ScreenEffect_DizzyCA.StrengthId, 0f);
			});
	}

	// Token: 0x060006D4 RID: 1748 RVA: 0x0001E974 File Offset: 0x0001CB74
	private void OnDisable()
	{
		Tween tween = this._tween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		this._tween = null;
		if (this._material != null && this._material.HasProperty(ScreenEffect_DizzyCA.StrengthId) && this._material.GetFloat(ScreenEffect_DizzyCA.StrengthId) != 0f)
		{
			this._material.SetFloat(ScreenEffect_DizzyCA.StrengthId, 0f);
		}
	}

	// Token: 0x040005D0 RID: 1488
	private static readonly int StrengthId = Shader.PropertyToID("_Strength");

	// Token: 0x040005D1 RID: 1489
	private static readonly int AngleId = Shader.PropertyToID("_Angle");

	// Token: 0x040005D2 RID: 1490
	private static readonly int AmountId = Shader.PropertyToID("_Amount");

	// Token: 0x040005D3 RID: 1491
	[SerializeField]
	private Material _material;

	// Token: 0x040005D4 RID: 1492
	[SerializeField]
	private float _duration = 1.5f;

	// Token: 0x040005D5 RID: 1493
	[SerializeField]
	private Ease _ease = Ease.OutQuad;

	// Token: 0x040005D6 RID: 1494
	[Tooltip("How many full rotations the split direction travels during the fade.")]
	[SerializeField]
	private float _turns = 1.5f;

	// Token: 0x040005D7 RID: 1495
	[Tooltip("Peak channel separation in UV space. 0.004 is roughly 7px at 1080p.")]
	[SerializeField]
	[Range(0f, 0.02f)]
	private float _amount = 0.004f;

	// Token: 0x040005D8 RID: 1496
	private Tween _tween;

	// Token: 0x040005D9 RID: 1497
	private float _progress;
}
