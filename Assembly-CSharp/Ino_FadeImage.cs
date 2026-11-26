using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000098 RID: 152
public class Ino_FadeImage : MonoBehaviour
{
	// Token: 0x0600048C RID: 1164 RVA: 0x00015ACB File Offset: 0x00013CCB
	private void OnValidate()
	{
		if (this._target == null)
		{
			this._target = base.GetComponent<Image>();
		}
	}

	// Token: 0x0600048D RID: 1165 RVA: 0x00015AE7 File Offset: 0x00013CE7
	private void Awake()
	{
		if (this._target == null)
		{
			this._target = base.GetComponent<Image>();
		}
	}

	// Token: 0x0600048E RID: 1166 RVA: 0x00015B03 File Offset: 0x00013D03
	public void Fade(float to)
	{
		this.Fade(this._target.color.a, to);
	}

	// Token: 0x0600048F RID: 1167 RVA: 0x00015B1C File Offset: 0x00013D1C
	public void Fade(float from, float to)
	{
		if (this._currentTween != null && this._currentTween.IsActive())
		{
			this._currentTween.Kill(false);
		}
		this._currentTween = this._target.DOFade(to, this._fadeDuration).From(from, true, false).SetEase(this._easeType)
			.SetUpdate(this._useUnscaledTime)
			.OnComplete(delegate
			{
				if (this._destroyOnComplete)
				{
					Object.Destroy(base.gameObject);
				}
			});
	}

	// Token: 0x06000490 RID: 1168 RVA: 0x00015B91 File Offset: 0x00013D91
	private void OnDestroy()
	{
		if (this._currentTween != null && this._currentTween.IsActive())
		{
			this._currentTween.Kill(false);
		}
	}

	// Token: 0x040003C8 RID: 968
	[SerializeField]
	private Image _target;

	// Token: 0x040003C9 RID: 969
	[Header("Fade Settings")]
	[SerializeField]
	private float _fadeDuration = 1f;

	// Token: 0x040003CA RID: 970
	[SerializeField]
	private bool _destroyOnComplete;

	// Token: 0x040003CB RID: 971
	[SerializeField]
	private Ease _easeType = Ease.InOutSine;

	// Token: 0x040003CC RID: 972
	[Tooltip("If true, fades to alpha 0. If false, fades to alpha 1.")]
	[SerializeField]
	private bool _useUnscaledTime;

	// Token: 0x040003CD RID: 973
	private Tweener _currentTween;
}
