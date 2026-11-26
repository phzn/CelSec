using System;
using System.Linq;
using UnityEngine;
using WorkflowSO;

namespace StatusEffects
{
	// Token: 0x0200018C RID: 396
	public class ModifyAttribute : IStatusEffectAction
	{
		// Token: 0x06000A4A RID: 2634 RVA: 0x0002AC13 File Offset: 0x00028E13
		public void OnUpdate(StatusEffect.Context context)
		{
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x0002AC18 File Offset: 0x00028E18
		public void OnAdd(StatusEffect.Context context)
		{
			Attribute attribute = context.target.GetAllNullable<Attribute>().FirstOrDefault<Attribute>((Attribute a) => a.type == this._attributeType);
			if (attribute != null)
			{
				attribute.AddModifier(this._modifier);
			}
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x0002AC58 File Offset: 0x00028E58
		public void OnRemove(StatusEffect.Context context)
		{
			Attribute attribute = context.target.GetAllNullable<Attribute>().FirstOrDefault<Attribute>((Attribute a) => a.type == this._attributeType);
			if (attribute != null)
			{
				attribute.RemoveModifier(this._modifier);
			}
		}

		// Token: 0x040008FF RID: 2303
		[SerializeField]
		private StringSO _attributeType;

		// Token: 0x04000900 RID: 2304
		[SerializeField]
		private Attribute.Modifier _modifier = new Attribute.Modifier();
	}
}
