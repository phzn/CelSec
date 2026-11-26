using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using ExtEvents;
using QuickLog;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000136 RID: 310
public class TransitionAnimation_Fade : MonoBehaviour, ITransitionAnimation, ILoggable
{
	// Token: 0x17000149 RID: 329
	// (get) Token: 0x0600083C RID: 2108 RVA: 0x00022F92 File Offset: 0x00021192
	// (set) Token: 0x0600083D RID: 2109 RVA: 0x00022F9A File Offset: 0x0002119A
	public bool debugMessages { get; private set; }

	// Token: 0x1400002D RID: 45
	// (add) Token: 0x0600083E RID: 2110 RVA: 0x00022FA4 File Offset: 0x000211A4
	// (remove) Token: 0x0600083F RID: 2111 RVA: 0x00022FDC File Offset: 0x000211DC
	public event Action OnCompleteIn;

	// Token: 0x1400002E RID: 46
	// (add) Token: 0x06000840 RID: 2112 RVA: 0x00023014 File Offset: 0x00021214
	// (remove) Token: 0x06000841 RID: 2113 RVA: 0x0002304C File Offset: 0x0002124C
	public event Action OnCompleteOut;

	// Token: 0x06000842 RID: 2114 RVA: 0x00023084 File Offset: 0x00021284
	public void PlayTransition_In(float duration)
	{
		this.Log(duration.ToString(), "PlayTransition_In");
		ExtEvent onInStart = this._OnInStart;
		if (onInStart != null)
		{
			onInStart.Invoke();
		}
		this._fadeImage.raycastTarget = true;
		this._fadeInstance.GetComponent<CanvasGroup>().DOFade(1f, duration).From(0f, true, false)
			.SetEase(this._easingIn)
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

	// Token: 0x06000843 RID: 2115 RVA: 0x00023108 File Offset: 0x00021308
	public void PlayTransition_Out(float duration)
	{
		this.Log(duration.ToString(), "PlayTransition_Out");
		ExtEvent onOutStart = this._OnOutStart;
		if (onOutStart != null)
		{
			onOutStart.Invoke();
		}
		this._fadeImage.raycastTarget = false;
		this._fadeInstance.GetComponent<CanvasGroup>().DOFade(0f, duration).From(1f, true, false)
			.SetEase(this._easingOut)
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

	// Token: 0x040006EC RID: 1772
	[SerializeField]
	private GameObject _fadeInstance;

	// Token: 0x040006ED RID: 1773
	[SerializeField]
	private Ease _easingIn = Ease.OutBounce;

	// Token: 0x040006EE RID: 1774
	[SerializeField]
	private Ease _easingOut = Ease.InSine;

	// Token: 0x040006EF RID: 1775
	[SerializeField]
	private Image _fadeImage;

	// Token: 0x040006F0 RID: 1776
	[SerializeField]
	private ExtEvent _OnInStart;

	// Token: 0x040006F1 RID: 1777
	[SerializeField]
	private ExtEvent _OnOutStart;
}
