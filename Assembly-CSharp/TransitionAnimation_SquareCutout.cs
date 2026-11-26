using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using ExtEvents;
using QuickLog;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000137 RID: 311
public class TransitionAnimation_SquareCutout : MonoBehaviour, ITransitionAnimation, ILoggable
{
	// Token: 0x1700014A RID: 330
	// (get) Token: 0x06000847 RID: 2119 RVA: 0x000231E7 File Offset: 0x000213E7
	// (set) Token: 0x06000848 RID: 2120 RVA: 0x000231EF File Offset: 0x000213EF
	public bool debugMessages { get; private set; }

	// Token: 0x1400002F RID: 47
	// (add) Token: 0x06000849 RID: 2121 RVA: 0x000231F8 File Offset: 0x000213F8
	// (remove) Token: 0x0600084A RID: 2122 RVA: 0x00023230 File Offset: 0x00021430
	public event Action OnCompleteIn;

	// Token: 0x14000030 RID: 48
	// (add) Token: 0x0600084B RID: 2123 RVA: 0x00023268 File Offset: 0x00021468
	// (remove) Token: 0x0600084C RID: 2124 RVA: 0x000232A0 File Offset: 0x000214A0
	public event Action OnCompleteOut;

	// Token: 0x0600084D RID: 2125 RVA: 0x000232D5 File Offset: 0x000214D5
	private void Awake()
	{
		SceneManager.activeSceneChanged += this.ReEnableCanvas;
	}

	// Token: 0x0600084E RID: 2126 RVA: 0x000232E8 File Offset: 0x000214E8
	private void OnDestroy()
	{
		SceneManager.activeSceneChanged -= this.ReEnableCanvas;
	}

	// Token: 0x0600084F RID: 2127 RVA: 0x000232FC File Offset: 0x000214FC
	public void PlayTransition_In(float duration)
	{
		this.Log(duration.ToString(), "PlayTransition_In");
		ExtEvent onInStart = this._OnInStart;
		if (onInStart != null)
		{
			onInStart.Invoke();
		}
		DOTween.To(() => this._maskRect.sizeDelta.x, delegate(float x)
		{
			this._maskRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, x);
		}, 0f, duration).From(1920f, true, false).SetEase(this._easingIn)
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
		DOTween.To(() => this._maskRect.sizeDelta.y, delegate(float x)
		{
			this._maskRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, x);
		}, 0f, duration).From(3072f, true, false).SetEase(this._easingIn)
			.SetUpdate(UpdateType.Normal, true);
	}

	// Token: 0x06000850 RID: 2128 RVA: 0x000233C4 File Offset: 0x000215C4
	public void PlayTransition_Out(float duration)
	{
		this.Log(duration.ToString(), "PlayTransition_Out");
		ExtEvent onOutStart = this._OnOutStart;
		if (onOutStart != null)
		{
			onOutStart.Invoke();
		}
		DOTween.To(() => this._maskRect.sizeDelta.x, delegate(float x)
		{
			this._maskRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, x);
		}, 1920f, duration).From(0f, true, false).SetEase(this._easingOut)
			.SetUpdate(UpdateType.Normal, true);
		DOTween.To(() => this._maskRect.sizeDelta.y, delegate(float x)
		{
			this._maskRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, x);
		}, 3072f, duration).From(0f, true, false).SetEase(this._easingOut)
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

	// Token: 0x06000851 RID: 2129 RVA: 0x00023489 File Offset: 0x00021689
	private void ReEnableCanvas(Scene _, Scene __)
	{
		this._canvas.enabled = false;
		this._canvas.enabled = true;
	}

	// Token: 0x040006F5 RID: 1781
	[SerializeField]
	private RectTransform _maskRect;

	// Token: 0x040006F6 RID: 1782
	[SerializeField]
	private Ease _easingIn = Ease.OutBounce;

	// Token: 0x040006F7 RID: 1783
	[SerializeField]
	private Ease _easingOut = Ease.InSine;

	// Token: 0x040006F8 RID: 1784
	[SerializeField]
	private Canvas _canvas;

	// Token: 0x040006F9 RID: 1785
	[SerializeField]
	private ExtEvent _OnInStart;

	// Token: 0x040006FA RID: 1786
	[SerializeField]
	private ExtEvent _OnOutStart;
}
