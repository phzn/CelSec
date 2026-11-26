using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000048 RID: 72
public class StimulationComponent : MonoBehaviour
{
	// Token: 0x1700004F RID: 79
	// (get) Token: 0x06000237 RID: 567 RVA: 0x0000BB90 File Offset: 0x00009D90
	// (set) Token: 0x06000238 RID: 568 RVA: 0x0000BB98 File Offset: 0x00009D98
	public FloatRef current { get; private set; }

	// Token: 0x17000050 RID: 80
	// (get) Token: 0x06000239 RID: 569 RVA: 0x0000BBA1 File Offset: 0x00009DA1
	// (set) Token: 0x0600023A RID: 570 RVA: 0x0000BBA9 File Offset: 0x00009DA9
	public FloatRef max { get; private set; }

	// Token: 0x0600023B RID: 571 RVA: 0x0000BBB2 File Offset: 0x00009DB2
	private void OnEnable()
	{
		this.current.OnChange_Register(new Action<float>(this.HandleChange), true);
	}

	// Token: 0x0600023C RID: 572 RVA: 0x0000BBCC File Offset: 0x00009DCC
	private void OnDisable()
	{
		this.current.OnChange_Unregister(new Action<float>(this.HandleChange));
	}

	// Token: 0x0600023D RID: 573 RVA: 0x0000BBE8 File Offset: 0x00009DE8
	private void LateUpdate()
	{
		if (this._changeBlocked.value)
		{
			return;
		}
		float num = -this._stimulationDecaySpeed.finalValue * Time.deltaTime;
		if (this.current.value <= 0f && num.IsNegative())
		{
			return;
		}
		if (this.current.value >= this.max.value && num.IsPositive())
		{
			return;
		}
		this.ChangeStimulation(num);
	}

	// Token: 0x0600023E RID: 574 RVA: 0x0000BC5C File Offset: 0x00009E5C
	public void ChangeStimulation(float change)
	{
		if (this._changeBlocked.value)
		{
			return;
		}
		if (this._hardPlayerStimulation && DifficultyManager.IsHard && change > 0f)
		{
			change *= DifficultyManager.Tuning.stimulationGain;
		}
		this.current.value += change;
	}

	// Token: 0x0600023F RID: 575 RVA: 0x0000BCB0 File Offset: 0x00009EB0
	private void HandleChange(float newValue)
	{
		if (this._changeBlocked.value)
		{
			return;
		}
		float num = newValue - this._oldValue;
		if (num.IsPositive())
		{
			num *= this._stimulationGainMultiplier.finalValue;
		}
		this.current.value = this.current.value.Clamp(0f, this.max.value);
		if (this.current.value >= this.max.value)
		{
			this.Orgasm();
		}
		this._oldValue = this.current.value;
	}

	// Token: 0x06000240 RID: 576 RVA: 0x0000BD44 File Offset: 0x00009F44
	public void Orgasm()
	{
		if (this._changeBlocked.value)
		{
			return;
		}
		Event<Void> onOrgasm = this._OnOrgasm;
		if (onOrgasm != null)
		{
			onOrgasm.Invoke();
		}
		this.current.value = 0f;
	}

	// Token: 0x06000241 RID: 577 RVA: 0x0000BD75 File Offset: 0x00009F75
	public void Debug_StimulationAdd10()
	{
		this.ChangeStimulation(20f);
	}

	// Token: 0x040001FE RID: 510
	[SerializeField]
	private Attribute _stimulationDecaySpeed;

	// Token: 0x040001FF RID: 511
	[SerializeField]
	private Attribute _stimulationGainMultiplier;

	// Token: 0x04000200 RID: 512
	[SerializeField]
	private bool _hardPlayerStimulation;

	// Token: 0x04000201 RID: 513
	[Space]
	[SerializeField]
	private ListSO<float> _stimulationGainMultipliers;

	// Token: 0x04000202 RID: 514
	[SerializeField]
	private Event<Void> _OnOrgasm;

	// Token: 0x04000203 RID: 515
	[SerializeField]
	private BoolSO _changeBlocked;

	// Token: 0x04000204 RID: 516
	private float _oldValue;
}
