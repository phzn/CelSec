using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020000F4 RID: 244
public class ScreenEffect_PostFXWeight : MonoBehaviour
{
	// Token: 0x060006DA RID: 1754 RVA: 0x0001EAB8 File Offset: 0x0001CCB8
	public void PlayEffect()
	{
		Tween tween = this._tween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		this._volume.enabled = true;
		this._tween = DOTween.To(() => this._volume.weight, delegate(float x)
		{
			this._volume.weight = x;
		}, this._to, this._duration).From(this._from, true, false).SetEase(this._ease)
			.OnComplete(delegate
			{
				this._volume.enabled = false;
			});
	}

	// Token: 0x040005DA RID: 1498
	[SerializeField]
	private float _from;

	// Token: 0x040005DB RID: 1499
	[SerializeField]
	private float _to = 1f;

	// Token: 0x040005DC RID: 1500
	[SerializeField]
	private float _duration;

	// Token: 0x040005DD RID: 1501
	[SerializeField]
	private Ease _ease = Ease.Linear;

	// Token: 0x040005DE RID: 1502
	[SerializeField]
	private Volume _volume;

	// Token: 0x040005DF RID: 1503
	private Tween _tween;
}
