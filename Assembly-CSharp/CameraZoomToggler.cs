using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000026 RID: 38
public class CameraZoomToggler : MonoBehaviour
{
	// Token: 0x060000DB RID: 219 RVA: 0x00005F60 File Offset: 0x00004160
	private void OnEnable()
	{
		this._zoomMultiplier.value = 1f;
	}

	// Token: 0x060000DC RID: 220 RVA: 0x00005F72 File Offset: 0x00004172
	private void OnDisable()
	{
		this._zoomMultiplier.value = 1f;
	}

	// Token: 0x060000DD RID: 221 RVA: 0x00005F84 File Offset: 0x00004184
	private void Update()
	{
		if (this._blockers.Any<BoolRef>((BoolRef x) => x.value))
		{
			return;
		}
		if (this._input.toggleZoom)
		{
			this.ToggleZoom();
		}
	}

	// Token: 0x060000DE RID: 222 RVA: 0x00005FD4 File Offset: 0x000041D4
	private void ToggleZoom()
	{
		this._currentZoomLevel = (this._currentZoomLevel + 1) % this._zoomLevels.Count;
		this._targetZoomValue = this._zoomLevels[this._currentZoomLevel];
		if (this._currentTween != null && this._currentTween.IsActive())
		{
			this._currentTween.Kill(false);
		}
		this._startZoomValue = this._zoomMultiplier.value;
		this._currentTween = DOTween.To(() => this._startZoomValue, delegate(float x)
		{
			this._zoomMultiplier.value = x;
		}, this._targetZoomValue, this._tweenDuration).SetEase(this._easeType).SetUpdate(this._useUnscaledTime);
		Event<Void> onZoom = this.OnZoom;
		if (onZoom == null)
		{
			return;
		}
		onZoom.Invoke();
	}

	// Token: 0x060000DF RID: 223 RVA: 0x00006099 File Offset: 0x00004299
	private void OnDestroy()
	{
		if (this._currentTween != null && this._currentTween.IsActive())
		{
			this._currentTween.Kill(false);
		}
	}

	// Token: 0x04000112 RID: 274
	[SerializeField]
	private InputSO _input;

	// Token: 0x04000113 RID: 275
	[SerializeField]
	private FloatSO _zoomMultiplier;

	// Token: 0x04000114 RID: 276
	[SerializeField]
	private List<float> _zoomLevels = new List<float> { 1f, 2f, 3f };

	// Token: 0x04000115 RID: 277
	[Header("DOTween Settings")]
	[SerializeField]
	private float _tweenDuration = 0.5f;

	// Token: 0x04000116 RID: 278
	[SerializeField]
	private Ease _easeType = Ease.OutQuad;

	// Token: 0x04000117 RID: 279
	[SerializeField]
	private bool _useUnscaledTime;

	// Token: 0x04000118 RID: 280
	private int _currentZoomLevel;

	// Token: 0x04000119 RID: 281
	private Tween _currentTween;

	// Token: 0x0400011A RID: 282
	private float _startZoomValue;

	// Token: 0x0400011B RID: 283
	private float _targetZoomValue;

	// Token: 0x0400011C RID: 284
	[SerializeField]
	private Event<Void> OnZoom;

	// Token: 0x0400011D RID: 285
	[SerializeField]
	private List<BoolRef> _blockers;
}
