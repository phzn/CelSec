using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020000F0 RID: 240
public class ScreenEffect_Fade : MonoBehaviour
{
	// Token: 0x060006C5 RID: 1733 RVA: 0x0001E5AC File Offset: 0x0001C7AC
	public void DebugFadeIn(float duration = 1f)
	{
		this.FadeIn(duration);
	}

	// Token: 0x060006C6 RID: 1734 RVA: 0x0001E5B5 File Offset: 0x0001C7B5
	public void DebugFadeOut(float duration = 1f)
	{
		this.FadeOut(duration);
	}

	// Token: 0x060006C7 RID: 1735 RVA: 0x0001E5C0 File Offset: 0x0001C7C0
	public void FadeIn(float duration)
	{
		Tweener tween = this._tween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		this._fadeImage.color = this._defaultColor;
		this._tween = this._fadeInstance.GetComponent<CanvasGroup>().DOFade(1f, duration).From(0f, true, false)
			.SetEase(this._ease);
	}

	// Token: 0x060006C8 RID: 1736 RVA: 0x0001E624 File Offset: 0x0001C824
	public void FadeOut(float duration)
	{
		Tweener tween = this._tween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		this._fadeImage.color = this._defaultColor;
		this._tween = this._fadeInstance.GetComponent<CanvasGroup>().DOFade(0f, duration).From(1f, true, false)
			.SetEase(this._ease);
	}

	// Token: 0x060006C9 RID: 1737 RVA: 0x0001E688 File Offset: 0x0001C888
	public void FadeIn(float duration, Color color)
	{
		Tweener tween = this._tween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		this._fadeImage.color = color;
		this._tween = this._fadeInstance.GetComponent<CanvasGroup>().DOFade(1f, duration).From(0f, true, false)
			.SetEase(this._ease);
	}

	// Token: 0x060006CA RID: 1738 RVA: 0x0001E6E8 File Offset: 0x0001C8E8
	public void FadeOut(float duration, Color color)
	{
		Tweener tween = this._tween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		this._fadeImage.color = color;
		this._tween = this._fadeInstance.GetComponent<CanvasGroup>().DOFade(0f, duration).From(1f, true, false)
			.SetEase(this._ease);
	}

	// Token: 0x040005C3 RID: 1475
	[SerializeField]
	private Ease _ease = Ease.Linear;

	// Token: 0x040005C4 RID: 1476
	[SerializeField]
	private Color _defaultColor = Color.black;

	// Token: 0x040005C5 RID: 1477
	[SerializeField]
	private GameObject _fadeInstance;

	// Token: 0x040005C6 RID: 1478
	[SerializeField]
	private Image _fadeImage;

	// Token: 0x040005C7 RID: 1479
	private Tweener _tween;
}
