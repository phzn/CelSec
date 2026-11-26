using System;
using System.Runtime.CompilerServices;
using MEC;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000EB RID: 235
public class SanityChangeFromSexBehaviour : MonoBehaviour, ILoggable
{
	// Token: 0x17000112 RID: 274
	// (get) Token: 0x060006A3 RID: 1699 RVA: 0x0001D5D7 File Offset: 0x0001B7D7
	// (set) Token: 0x060006A4 RID: 1700 RVA: 0x0001D5DF File Offset: 0x0001B7DF
	public bool debugMessages { get; private set; }

	// Token: 0x060006A5 RID: 1701 RVA: 0x0001D5E8 File Offset: 0x0001B7E8
	private void OnEnable()
	{
		this._isHavingSex.OnChange_Register(new Action<bool>(this.SetTickingState), true);
	}

	// Token: 0x060006A6 RID: 1702 RVA: 0x0001D602 File Offset: 0x0001B802
	private void OnDisable()
	{
		this._isHavingSex.OnChange_Unregister(new Action<bool>(this.SetTickingState));
	}

	// Token: 0x060006A7 RID: 1703 RVA: 0x0001D61B File Offset: 0x0001B81B
	private void SetTickingState(bool shouldTick)
	{
		if (shouldTick)
		{
			this._handle = Timing.CallPeriodically(float.PositiveInfinity, this._timeBetweenTicks, new Action(this.<SetTickingState>g__ChangeSanity|14_0), null);
			return;
		}
		Timing.KillCoroutines(this._handle);
	}

	// Token: 0x060006A9 RID: 1705 RVA: 0x0001D67C File Offset: 0x0001B87C
	[CompilerGenerated]
	private void <SetTickingState>g__ChangeSanity|14_0()
	{
		float num = Mathf.InverseLerp(0f, this._maxCorruption.runtimeSO.value, this._currentCorruption.runtimeSO.value);
		this._currentSanity.runtimeSO.value += Mathf.Lerp(this._sanityChangeMinCorruption, this._sanityChangeMaxCorruption, num);
		this.Log(string.Format("Changed sanity from sex. Current corruption: {0}, Current sanity: {1}", this._currentCorruption.runtimeSO.value, this._currentSanity.runtimeSO.value), "SetTickingState");
	}

	// Token: 0x0400059D RID: 1437
	[SerializeField]
	private float _timeBetweenTicks = 5f;

	// Token: 0x0400059E RID: 1438
	[SerializeField]
	private float _sanityChangeMinCorruption = -5f;

	// Token: 0x0400059F RID: 1439
	[SerializeField]
	private float _sanityChangeMaxCorruption = 5f;

	// Token: 0x040005A0 RID: 1440
	[SerializeField]
	private BoolGO _isHavingSex;

	// Token: 0x040005A1 RID: 1441
	[SerializeField]
	private FloatGONew _currentCorruption;

	// Token: 0x040005A2 RID: 1442
	[SerializeField]
	private FloatGONew _maxCorruption;

	// Token: 0x040005A3 RID: 1443
	[SerializeField]
	private FloatGONew _currentSanity;

	// Token: 0x040005A5 RID: 1445
	private CoroutineHandle _handle;
}
