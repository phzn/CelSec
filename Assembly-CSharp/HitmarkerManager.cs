using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;
using WorkflowSO;

// Token: 0x02000088 RID: 136
public class HitmarkerManager : MonoBehaviour
{
	// Token: 0x0600043B RID: 1083 RVA: 0x000140FC File Offset: 0x000122FC
	public void ActivateHitmarker(bool isCritical)
	{
		if (this._blockers.Any<BoolRef>((BoolRef b) => b.value))
		{
			return;
		}
		if (this._activeHitmarker != null)
		{
			Tween currentAnimation = this._currentAnimation;
			if (currentAnimation != null)
			{
				currentAnimation.Kill(false);
			}
			this._activeHitmarker.gameObject.SetActive(false);
		}
		Image hitmarker = (isCritical ? this._criticalHitmarker : this._normalHitmarker);
		float num = (isCritical ? this._criticalDuration : this._normalDuration);
		float num2 = (isCritical ? this._criticalScalePunchAmount : this._normalScalePunchAmount);
		this._activeHitmarker = hitmarker;
		hitmarker.gameObject.SetActive(true);
		hitmarker.rectTransform.localScale = Vector3.one * this._baseScale;
		this._currentAnimation = DOTween.Sequence().Append(hitmarker.rectTransform.DOScale(Vector3.one * this._baseScale, num).From(Vector3.one * num2 * this._baseScale, true, false).SetEase(this._ease)).Join(hitmarker.DOFade(0f, num).From(1f, true, false).SetEase(this._ease))
			.OnComplete(delegate
			{
				this._activeHitmarker = null;
				hitmarker.gameObject.SetActive(false);
			})
			.SetUpdate(UpdateType.Normal, true);
		this.UpdateHitmarkerPosition();
	}

	// Token: 0x0600043C RID: 1084 RVA: 0x00014290 File Offset: 0x00012490
	private void Update()
	{
		if (this._activeHitmarker != null)
		{
			this.UpdateHitmarkerPosition();
		}
	}

	// Token: 0x0600043D RID: 1085 RVA: 0x000142A8 File Offset: 0x000124A8
	private void UpdateHitmarkerPosition()
	{
		Vector3 mousePosition = Input.mousePosition;
		Vector2 vector;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(this._canvas.GetComponent<RectTransform>(), mousePosition, this._canvas.worldCamera, out vector);
		this._activeHitmarker.rectTransform.anchoredPosition = vector;
	}

	// Token: 0x0400037F RID: 895
	[SerializeField]
	private float _baseScale = 1f;

	// Token: 0x04000380 RID: 896
	[SerializeField]
	private Ease _ease = Ease.OutBack;

	// Token: 0x04000381 RID: 897
	[SerializeField]
	private float _normalScalePunchAmount = 1.2f;

	// Token: 0x04000382 RID: 898
	[SerializeField]
	private float _normalDuration = 0.2f;

	// Token: 0x04000383 RID: 899
	[SerializeField]
	private float _criticalScalePunchAmount = 1.4f;

	// Token: 0x04000384 RID: 900
	[SerializeField]
	private float _criticalDuration = 0.3f;

	// Token: 0x04000385 RID: 901
	[SerializeField]
	private Canvas _canvas;

	// Token: 0x04000386 RID: 902
	[SerializeField]
	private Image _normalHitmarker;

	// Token: 0x04000387 RID: 903
	[SerializeField]
	private Image _criticalHitmarker;

	// Token: 0x04000388 RID: 904
	[SerializeField]
	private List<BoolRef> _blockers;

	// Token: 0x04000389 RID: 905
	private Image _activeHitmarker;

	// Token: 0x0400038A RID: 906
	private Tween _currentAnimation;
}
