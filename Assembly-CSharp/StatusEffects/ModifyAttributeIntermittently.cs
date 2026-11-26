using System;
using System.Linq;
using MEC;
using UnityEngine;
using WorkflowSO;

namespace StatusEffects
{
	// Token: 0x0200018D RID: 397
	public class ModifyAttributeIntermittently : IStatusEffectAction
	{
		// Token: 0x06000A50 RID: 2640 RVA: 0x0002ACD1 File Offset: 0x00028ED1
		public void OnUpdate(StatusEffect.Context context)
		{
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x0002ACD4 File Offset: 0x00028ED4
		public void OnAdd(StatusEffect.Context context)
		{
			this._handle = Timing.CallPeriodically(float.PositiveInfinity, this._timeBetweenToggles, delegate
			{
				this.Toggle(context);
			}, Segment.Update, context.target.gameObject, null);
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x0002AD2C File Offset: 0x00028F2C
		private void Toggle(StatusEffect.Context context)
		{
			this._isToggled.value = !this._isToggled.value;
			Attribute attribute = context.target.GetAllNullable<Attribute>().FirstOrDefault<Attribute>((Attribute a) => a.type == this._attributeType);
			if (attribute == null)
			{
				return;
			}
			if (this._isToggled.value)
			{
				attribute.AddModifier(this._modifier);
				return;
			}
			attribute.RemoveModifier(this._modifier);
		}

		// Token: 0x06000A53 RID: 2643 RVA: 0x0002ADA0 File Offset: 0x00028FA0
		public void OnRemove(StatusEffect.Context context)
		{
			Timing.KillCoroutines(this._handle);
			this._isToggled.value = false;
			Attribute attribute = context.target.GetAllNullable<Attribute>().FirstOrDefault<Attribute>((Attribute a) => a.type == this._attributeType);
			if (attribute != null)
			{
				attribute.RemoveModifier(this._modifier);
			}
		}

		// Token: 0x04000901 RID: 2305
		[SerializeField]
		private StringSO _attributeType;

		// Token: 0x04000902 RID: 2306
		[SerializeField]
		private Attribute.Modifier _modifier = new Attribute.Modifier();

		// Token: 0x04000903 RID: 2307
		[SerializeField]
		private float _timeBetweenToggles = 2f;

		// Token: 0x04000904 RID: 2308
		[SerializeField]
		private BoolRef _isToggled;

		// Token: 0x04000905 RID: 2309
		private CoroutineHandle _handle;
	}
}
