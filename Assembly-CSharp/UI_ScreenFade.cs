using System;
using System.Collections.Generic;
using MEC;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200014A RID: 330
public class UI_ScreenFade : MonoBehaviour
{
	// Token: 0x060008D4 RID: 2260 RVA: 0x00024CB1 File Offset: 0x00022EB1
	public void FadeOut(float fadeTime)
	{
		Timing.RunCoroutineSingleton(this.FadeCoroutine(0f, 1f, fadeTime).CancelWith(base.gameObject), Segment.RealtimeUpdate, this.GetHashCode(), SingletonBehavior.Overwrite);
	}

	// Token: 0x060008D5 RID: 2261 RVA: 0x00024CDD File Offset: 0x00022EDD
	public void FadeIn(float fadeTime)
	{
		Timing.RunCoroutineSingleton(this.FadeCoroutine(1f, 0f, fadeTime).CancelWith(base.gameObject), Segment.RealtimeUpdate, this.GetHashCode(), SingletonBehavior.Overwrite);
	}

	// Token: 0x060008D6 RID: 2262 RVA: 0x00024D09 File Offset: 0x00022F09
	private IEnumerator<float> FadeCoroutine(float startAlpha, float endAlpha, float fadeTime)
	{
		Color color = this._imageCoveringScreen.color;
		color.a = startAlpha;
		this._imageCoveringScreen.color = color;
		float timer = 0f;
		while (timer < fadeTime)
		{
			color.a = Mathf.Lerp(startAlpha, endAlpha, timer / fadeTime);
			this._imageCoveringScreen.color = color;
			timer += Time.unscaledDeltaTime;
			yield return float.NegativeInfinity;
		}
		color.a = endAlpha;
		this._imageCoveringScreen.color = color;
		yield break;
	}

	// Token: 0x04000765 RID: 1893
	[SerializeField]
	private Image _imageCoveringScreen;
}
