using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

// Token: 0x02000097 RID: 151
public class Ino_FadeCanvasGroup : MonoBehaviour
{
	// Token: 0x06000488 RID: 1160 RVA: 0x00015A39 File Offset: 0x00013C39
	public void FadeIn()
	{
		this._canvasGroup.DOFade(1f, this._fadeDuration).SetEase(this._ease);
	}

	// Token: 0x06000489 RID: 1161 RVA: 0x00015A5D File Offset: 0x00013C5D
	public void FadeOut()
	{
		this._canvasGroup.DOFade(0f, this._fadeDuration).SetEase(this._ease);
	}

	// Token: 0x0600048A RID: 1162 RVA: 0x00015A81 File Offset: 0x00013C81
	public void FadeOutFromStart()
	{
		this._canvasGroup.DOFade(0f, this._fadeDuration).SetEase(this._ease).From(1f, true, false);
	}

	// Token: 0x040003C5 RID: 965
	[SerializeField]
	private CanvasGroup _canvasGroup;

	// Token: 0x040003C6 RID: 966
	[SerializeField]
	private float _fadeDuration = 0.5f;

	// Token: 0x040003C7 RID: 967
	[SerializeField]
	private Ease _ease = Ease.Linear;
}
