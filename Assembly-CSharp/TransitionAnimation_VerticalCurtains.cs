using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using ExtEvents;
using QuickLog;
using UnityEngine;

// Token: 0x02000138 RID: 312
public class TransitionAnimation_VerticalCurtains : MonoBehaviour, ITransitionAnimation, ILoggable
{
	// Token: 0x1700014B RID: 331
	// (get) Token: 0x0600085D RID: 2141 RVA: 0x00023584 File Offset: 0x00021784
	// (set) Token: 0x0600085E RID: 2142 RVA: 0x0002358C File Offset: 0x0002178C
	public bool debugMessages { get; private set; }

	// Token: 0x14000031 RID: 49
	// (add) Token: 0x0600085F RID: 2143 RVA: 0x00023598 File Offset: 0x00021798
	// (remove) Token: 0x06000860 RID: 2144 RVA: 0x000235D0 File Offset: 0x000217D0
	public event Action OnCompleteIn;

	// Token: 0x14000032 RID: 50
	// (add) Token: 0x06000861 RID: 2145 RVA: 0x00023608 File Offset: 0x00021808
	// (remove) Token: 0x06000862 RID: 2146 RVA: 0x00023640 File Offset: 0x00021840
	public event Action OnCompleteOut;

	// Token: 0x06000863 RID: 2147 RVA: 0x00023678 File Offset: 0x00021878
	public void PlayTransition_In(float duration)
	{
		this.Log(duration.ToString(), "PlayTransition_In");
		this.ResetAnchors();
		this._topRect.SetTop(0f);
		this._topRect.SetBottom(1080f);
		this._bottomRect.SetTop(1080f);
		this._bottomRect.SetBottom(0f);
		ExtEvent onInStart = this._OnInStart;
		if (onInStart != null)
		{
			onInStart.Invoke();
		}
		DOTween.To(() => this._topRect.GetBottom(), delegate(float y)
		{
			this._topRect.SetBottom(y);
		}, 540f, duration).From(1080f, true, false).SetEase(this._easingIn)
			.SetUpdate(UpdateType.Normal, true);
		DOTween.To(() => this._bottomRect.GetTop(), delegate(float y)
		{
			this._bottomRect.SetTop(y);
		}, 540f, duration).From(1080f, true, false).SetEase(this._easingIn)
			.SetUpdate(UpdateType.Normal, true)
			.OnComplete(delegate
			{
				Action onCompleteIn = this.OnCompleteIn;
				if (onCompleteIn != null)
				{
					onCompleteIn();
				}
				this.Log("Complete", "PlayTransition_In");
			});
	}

	// Token: 0x06000864 RID: 2148 RVA: 0x00023784 File Offset: 0x00021984
	public void PlayTransition_Out(float duration)
	{
		this.Log(duration.ToString(), "PlayTransition_Out");
		this.ResetAnchors();
		ExtEvent onOutStart = this._OnOutStart;
		if (onOutStart != null)
		{
			onOutStart.Invoke();
		}
		this._topRect.SetTop(0f);
		this._topRect.SetBottom(540f);
		this._bottomRect.SetTop(540f);
		this._bottomRect.SetBottom(0f);
		DOTween.To(() => this._topRect.GetBottom(), delegate(float y)
		{
			this._topRect.SetBottom(y);
		}, 1080f, duration).From(540f, true, false).SetEase(this._easingOut)
			.SetUpdate(UpdateType.Normal, true);
		DOTween.To(() => this._bottomRect.GetTop(), delegate(float y)
		{
			this._bottomRect.SetTop(y);
		}, 1080f, duration).From(540f, true, false).SetEase(this._easingOut)
			.SetUpdate(UpdateType.Normal, true)
			.OnComplete(delegate
			{
				Action onCompleteOut = this.OnCompleteOut;
				if (onCompleteOut != null)
				{
					onCompleteOut();
				}
				this.Log("Complete", "PlayTransition_Out");
			});
	}

	// Token: 0x06000865 RID: 2149 RVA: 0x00023890 File Offset: 0x00021A90
	private void ResetAnchors()
	{
		this.Log("", "ResetAnchors");
		this._topRect.offsetMin = new Vector2(this._topRect.offsetMax.x, 0f);
		this._bottomRect.offsetMax = new Vector2(this._bottomRect.offsetMin.x, 0f);
	}

	// Token: 0x040006FE RID: 1790
	[SerializeField]
	private RectTransform _topRect;

	// Token: 0x040006FF RID: 1791
	[SerializeField]
	private RectTransform _bottomRect;

	// Token: 0x04000700 RID: 1792
	[SerializeField]
	private Ease _easingIn = Ease.OutBounce;

	// Token: 0x04000701 RID: 1793
	[SerializeField]
	private Ease _easingOut = Ease.InSine;

	// Token: 0x04000702 RID: 1794
	[SerializeField]
	private ExtEvent _OnInStart;

	// Token: 0x04000703 RID: 1795
	[SerializeField]
	private ExtEvent _OnOutStart;
}
