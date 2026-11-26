using System;
using System.Collections.Generic;
using System.Linq;
using QuickLog;
using StatusEffects;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200004A RID: 74
public class ConstantStatusEffectApplier : MonoBehaviour, ILoggable
{
	// Token: 0x17000054 RID: 84
	// (get) Token: 0x06000253 RID: 595 RVA: 0x0000C26C File Offset: 0x0000A46C
	// (set) Token: 0x06000254 RID: 596 RVA: 0x0000C274 File Offset: 0x0000A474
	public bool debugMessages { get; private set; }

	// Token: 0x06000255 RID: 597 RVA: 0x0000C27D File Offset: 0x0000A47D
	private void AddStatusEffectThreshold()
	{
		this._statusEffectThresholds.Add(new ConstantStatusEffectApplier.Threshold
		{
			valuePercentageThreshold = 0f,
			statusEffect = null
		});
	}

	// Token: 0x06000256 RID: 598 RVA: 0x0000C2A1 File Offset: 0x0000A4A1
	private void OnEnable()
	{
		this._current.OnChange_Register(new Action<float>(this.OnValueChanged), true);
	}

	// Token: 0x06000257 RID: 599 RVA: 0x0000C2BB File Offset: 0x0000A4BB
	private void OnDisable()
	{
		this._current.OnChange_Unregister(new Action<float>(this.OnValueChanged));
	}

	// Token: 0x06000258 RID: 600 RVA: 0x0000C2D4 File Offset: 0x0000A4D4
	private void OnValueChanged(float newValue)
	{
		float currentValuePercentage = newValue / this._max.value;
		ConstantStatusEffectApplier.Threshold threshold = this._statusEffectThresholds.OrderByDescending<ConstantStatusEffectApplier.Threshold, float>((ConstantStatusEffectApplier.Threshold x) => x.valuePercentageThreshold).FirstOrDefault<ConstantStatusEffectApplier.Threshold>((ConstantStatusEffectApplier.Threshold x) => currentValuePercentage >= x.valuePercentageThreshold);
		string text = "Current value: {0} / {1} = {2} | Threshold: {3} | Effect: {4}";
		object[] array = new object[5];
		array[0] = newValue;
		array[1] = this._max.value;
		array[2] = currentValuePercentage;
		array[3] = threshold;
		int num = 4;
		object obj;
		if (threshold == null)
		{
			obj = null;
		}
		else
		{
			StatusEffect statusEffect = threshold.statusEffect;
			obj = ((statusEffect != null) ? statusEffect.name : null);
		}
		array[num] = obj ?? "None";
		this.Log(string.Format(text, array), "OnValueChanged");
		Object @object = ((threshold != null) ? threshold.statusEffect : null);
		ConstantStatusEffectApplier.Threshold activeThreshold = this._activeThreshold;
		if (@object != ((activeThreshold != null) ? activeThreshold.statusEffect : null))
		{
			ConstantStatusEffectApplier.Threshold activeThreshold2 = this._activeThreshold;
			if (((activeThreshold2 != null) ? activeThreshold2.statusEffect : null) != null)
			{
				this._statusEffectHaver.SetToggleableStatusEffect(this._activeThreshold.statusEffect, false);
			}
			if (((threshold != null) ? threshold.statusEffect : null) != null)
			{
				this._statusEffectHaver.SetToggleableStatusEffect(threshold.statusEffect, true);
				this._activeThreshold = threshold;
			}
		}
	}

	// Token: 0x0400021C RID: 540
	[SerializeField]
	private FloatRef _current;

	// Token: 0x0400021D RID: 541
	[SerializeField]
	private FloatRef _max;

	// Token: 0x0400021E RID: 542
	[SerializeField]
	private StatusEffectHaver _statusEffectHaver;

	// Token: 0x0400021F RID: 543
	[SerializeField]
	private List<ConstantStatusEffectApplier.Threshold> _statusEffectThresholds = new List<ConstantStatusEffectApplier.Threshold>();

	// Token: 0x04000220 RID: 544
	private ConstantStatusEffectApplier.Threshold _activeThreshold;

	// Token: 0x020001D9 RID: 473
	[Serializable]
	public class Threshold
	{
		// Token: 0x04000A05 RID: 2565
		[SerializeField]
		[Range(0f, 1f)]
		public float valuePercentageThreshold;

		// Token: 0x04000A06 RID: 2566
		[SerializeField]
		public StatusEffect statusEffect;
	}
}
