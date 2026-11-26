using System;
using System.Collections.Generic;
using System.Linq;
using MEC;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200011C RID: 284
public class StaminaHaver : MonoBehaviour
{
	// Token: 0x17000136 RID: 310
	// (get) Token: 0x060007A0 RID: 1952 RVA: 0x00021148 File Offset: 0x0001F348
	// (set) Token: 0x060007A1 RID: 1953 RVA: 0x00021150 File Offset: 0x0001F350
	public FloatRef current { get; private set; }

	// Token: 0x17000137 RID: 311
	// (get) Token: 0x060007A2 RID: 1954 RVA: 0x00021159 File Offset: 0x0001F359
	// (set) Token: 0x060007A3 RID: 1955 RVA: 0x00021161 File Offset: 0x0001F361
	public FloatRef max { get; private set; }

	// Token: 0x060007A4 RID: 1956 RVA: 0x0002116A File Offset: 0x0001F36A
	private void OnValidate()
	{
		this.current.value = this.max.value;
	}

	// Token: 0x060007A5 RID: 1957 RVA: 0x00021182 File Offset: 0x0001F382
	private void OnEnable()
	{
		this.current.value = this.max.value;
		this.current.OnChange_Register(new Action<float>(this.OnChange), false);
	}

	// Token: 0x060007A6 RID: 1958 RVA: 0x000211B2 File Offset: 0x0001F3B2
	private void OnDisable()
	{
		this.current.OnChange_Unregister(new Action<float>(this.OnChange));
	}

	// Token: 0x060007A7 RID: 1959 RVA: 0x000211CB File Offset: 0x0001F3CB
	public void DecreaseStamina(FloatGO change)
	{
		this.ChangeStamina(-change.value);
	}

	// Token: 0x060007A8 RID: 1960 RVA: 0x000211DA File Offset: 0x0001F3DA
	public void ChangeStamina(float change)
	{
		this.current.value += change;
		this.current.value = Mathf.Clamp(this.current.value, 0f, this.max.value);
	}

	// Token: 0x060007A9 RID: 1961 RVA: 0x0002121A File Offset: 0x0001F41A
	private void OnChange(float newValue)
	{
		if ((newValue - this._previouseValue).IsNegative())
		{
			Timing.RunCoroutineSingleton(this._WaitThenRegenerate().CancelWith(base.gameObject), this.GetHashCode(), SingletonBehavior.Overwrite);
		}
		this._previouseValue = newValue;
	}

	// Token: 0x060007AA RID: 1962 RVA: 0x00021250 File Offset: 0x0001F450
	private IEnumerator<float> _WaitThenRegenerate()
	{
		yield return Timing.WaitUntilFalse(() => this._regainBlockers.Any<BoolRef>((BoolRef x) => x.value));
		yield return Timing.WaitForSeconds(this._regainDelay.finalValue);
		while (this.current.value < this.max.value)
		{
			this.current.value += this._regainSpeed.finalValue * Timing.DeltaTime;
			yield return 0f;
		}
		yield break;
	}

	// Token: 0x0400067D RID: 1661
	[SerializeField]
	private Attribute _regainDelay;

	// Token: 0x0400067E RID: 1662
	[SerializeField]
	private Attribute _regainSpeed;

	// Token: 0x0400067F RID: 1663
	[SerializeField]
	private List<BoolRef> _regainBlockers;

	// Token: 0x04000680 RID: 1664
	private float _previouseValue = -1f;
}
