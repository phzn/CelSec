using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

// Token: 0x02000135 RID: 309
public class ToggleFlicker : MonoBehaviour
{
	// Token: 0x17000146 RID: 326
	// (get) Token: 0x0600082E RID: 2094 RVA: 0x00022C10 File Offset: 0x00020E10
	public bool IsProcessActive
	{
		get
		{
			return this._isProcessActive;
		}
	}

	// Token: 0x17000147 RID: 327
	// (get) Token: 0x0600082F RID: 2095 RVA: 0x00022C18 File Offset: 0x00020E18
	public bool CurrentVisualIsOn
	{
		get
		{
			return this._currentVisualIsOn;
		}
	}

	// Token: 0x17000148 RID: 328
	// (get) Token: 0x06000830 RID: 2096 RVA: 0x00022C20 File Offset: 0x00020E20
	public bool IsStable
	{
		get
		{
			return this._currentPhase == ToggleFlicker.FlickerPhase.StableOn;
		}
	}

	// Token: 0x06000831 RID: 2097 RVA: 0x00022C2B File Offset: 0x00020E2B
	private void OnEnable()
	{
	}

	// Token: 0x06000832 RID: 2098 RVA: 0x00022C2D File Offset: 0x00020E2D
	private void OnDisable()
	{
		this.StopFlickerProcess(false);
	}

	// Token: 0x06000833 RID: 2099 RVA: 0x00022C38 File Offset: 0x00020E38
	public void StartFlickerProcess()
	{
		if (this._isProcessActive)
		{
			return;
		}
		if (!base.enabled || !base.gameObject.activeInHierarchy)
		{
			return;
		}
		this._isProcessActive = true;
		this.SetVisualState(this._currentPhase == ToggleFlicker.FlickerPhase.StableOn, true);
		if (this._currentPhase == ToggleFlicker.FlickerPhase.StableOn)
		{
			this.ScheduleSubFlickerSequence();
			return;
		}
		this.StartSubFlickerSequence();
	}

	// Token: 0x06000834 RID: 2100 RVA: 0x00022C90 File Offset: 0x00020E90
	public void StopFlickerProcess(bool forceFinalStateOn = true)
	{
		if (!this._isProcessActive)
		{
			return;
		}
		this._isProcessActive = false;
		Tween activeTween = this._activeTween;
		if (activeTween != null)
		{
			activeTween.Kill(false);
		}
		this._activeTween = null;
		this._subFlickersRemaining = 0;
		if (forceFinalStateOn)
		{
			this.SetVisualState(true, true);
			this._currentPhase = ToggleFlicker.FlickerPhase.StableOn;
		}
	}

	// Token: 0x06000835 RID: 2101 RVA: 0x00022CDF File Offset: 0x00020EDF
	public void ForceStateManual(bool turnOn)
	{
		this.StopFlickerProcess(false);
		this.SetVisualState(turnOn, true);
		this._currentPhase = (turnOn ? ToggleFlicker.FlickerPhase.StableOn : ToggleFlicker.FlickerPhase.SubFlickering);
	}

	// Token: 0x06000836 RID: 2102 RVA: 0x00022D00 File Offset: 0x00020F00
	private void ScheduleSubFlickerSequence()
	{
		if (!this._isProcessActive)
		{
			return;
		}
		this._currentPhase = ToggleFlicker.FlickerPhase.StableOn;
		this.SetVisualState(true, false);
		float num = Random.Range(this._stableOnDurationRange.x, this._stableOnDurationRange.y);
		Tween activeTween = this._activeTween;
		if (activeTween != null)
		{
			activeTween.Kill(false);
		}
		this._activeTween = DOVirtual.DelayedCall(num, new TweenCallback(this.StartSubFlickerSequence), false);
	}

	// Token: 0x06000837 RID: 2103 RVA: 0x00022D6C File Offset: 0x00020F6C
	private void StartSubFlickerSequence()
	{
		if (!this._isProcessActive)
		{
			return;
		}
		this._currentPhase = ToggleFlicker.FlickerPhase.SubFlickering;
		this._subFlickersRemaining = Random.Range(this._minMaxSubFlickers.x, this._minMaxSubFlickers.y + 1);
		UnityEvent onFlickerSequenceStart = this._onFlickerSequenceStart;
		if (onFlickerSequenceStart != null)
		{
			onFlickerSequenceStart.Invoke();
		}
		this.ExecuteNextSubFlickerOff();
	}

	// Token: 0x06000838 RID: 2104 RVA: 0x00022DC4 File Offset: 0x00020FC4
	private void ExecuteNextSubFlickerOff()
	{
		if (!this._isProcessActive || this._currentPhase != ToggleFlicker.FlickerPhase.SubFlickering || this._subFlickersRemaining <= 0)
		{
			this.ScheduleSubFlickerSequence();
			return;
		}
		this.SetVisualState(false, false);
		UnityEvent onSubFlickOff = this._onSubFlickOff;
		if (onSubFlickOff != null)
		{
			onSubFlickOff.Invoke();
		}
		float num = Random.Range(this._subFlickerOffDurationRange.x, this._subFlickerOffDurationRange.y);
		Tween activeTween = this._activeTween;
		if (activeTween != null)
		{
			activeTween.Kill(false);
		}
		this._activeTween = DOVirtual.DelayedCall(num, new TweenCallback(this.ExecuteNextSubFlickerOn), false);
	}

	// Token: 0x06000839 RID: 2105 RVA: 0x00022E54 File Offset: 0x00021054
	private void ExecuteNextSubFlickerOn()
	{
		if (!this._isProcessActive || this._currentPhase != ToggleFlicker.FlickerPhase.SubFlickering)
		{
			return;
		}
		this.SetVisualState(true, false);
		UnityEvent onSubFlickOn = this._onSubFlickOn;
		if (onSubFlickOn != null)
		{
			onSubFlickOn.Invoke();
		}
		this._subFlickersRemaining--;
		if (this._subFlickersRemaining <= 0)
		{
			this.ScheduleSubFlickerSequence();
			return;
		}
		float num = Random.Range(this._subFlickerOnDurationRange.x, this._subFlickerOnDurationRange.y);
		Tween activeTween = this._activeTween;
		if (activeTween != null)
		{
			activeTween.Kill(false);
		}
		this._activeTween = DOVirtual.DelayedCall(num, new TweenCallback(this.ExecuteNextSubFlickerOff), false);
	}

	// Token: 0x0600083A RID: 2106 RVA: 0x00022EF1 File Offset: 0x000210F1
	private void SetVisualState(bool isOn, bool force = false)
	{
		if (this._currentVisualIsOn == isOn && !force)
		{
			return;
		}
		this._currentVisualIsOn = isOn;
		this._onGO.SetActive(this._currentVisualIsOn);
		this._offGO.SetActive(!this._currentVisualIsOn);
	}

	// Token: 0x040006DE RID: 1758
	[SerializeField]
	private GameObject _onGO;

	// Token: 0x040006DF RID: 1759
	[SerializeField]
	private GameObject _offGO;

	// Token: 0x040006E0 RID: 1760
	[SerializeField]
	private Vector2 _stableOnDurationRange = new Vector2(20f, 80f);

	// Token: 0x040006E1 RID: 1761
	[SerializeField]
	private Vector2Int _minMaxSubFlickers = new Vector2Int(1, 3);

	// Token: 0x040006E2 RID: 1762
	[SerializeField]
	private Vector2 _subFlickerOffDurationRange = new Vector2(0.03f, 0.1f);

	// Token: 0x040006E3 RID: 1763
	[SerializeField]
	private Vector2 _subFlickerOnDurationRange = new Vector2(0.02f, 0.08f);

	// Token: 0x040006E4 RID: 1764
	[SerializeField]
	private UnityEvent _onFlickerSequenceStart;

	// Token: 0x040006E5 RID: 1765
	[SerializeField]
	private UnityEvent _onSubFlickOff;

	// Token: 0x040006E6 RID: 1766
	[SerializeField]
	private UnityEvent _onSubFlickOn;

	// Token: 0x040006E7 RID: 1767
	private ToggleFlicker.FlickerPhase _currentPhase;

	// Token: 0x040006E8 RID: 1768
	private Tween _activeTween;

	// Token: 0x040006E9 RID: 1769
	private bool _isProcessActive;

	// Token: 0x040006EA RID: 1770
	private bool _currentVisualIsOn = true;

	// Token: 0x040006EB RID: 1771
	private int _subFlickersRemaining;

	// Token: 0x0200025E RID: 606
	private enum FlickerPhase
	{
		// Token: 0x04000B78 RID: 2936
		StableOn,
		// Token: 0x04000B79 RID: 2937
		SubFlickering
	}
}
