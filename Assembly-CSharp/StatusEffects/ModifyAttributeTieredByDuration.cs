using System;
using System.Linq;
using UnityEngine;
using WorkflowSO;

namespace StatusEffects
{
	// Token: 0x0200018E RID: 398
	public class ModifyAttributeTieredByDuration : IStatusEffectAction
	{
		// Token: 0x06000A57 RID: 2647 RVA: 0x0002AE3C File Offset: 0x0002903C
		public void OnUpdate(StatusEffect.Context context)
		{
			if (context.remainingDuration == null || context.maxDuration == null)
			{
				Debug.LogError("Attempted to update a scaled status effect without a duration");
				return;
			}
			Attribute attribute = context.target.GetAllNullable<Attribute>().FirstOrDefault<Attribute>((Attribute a) => a.type == this._attributeType);
			if (attribute == null)
			{
				return;
			}
			float num = context.remainingDuration.Value / context.maxDuration.Value;
			Attribute.Modifier modifierForProgress = this.GetModifierForProgress(num);
			if (modifierForProgress != this._activeModifier)
			{
				if (this._activeModifier != null)
				{
					attribute.RemoveModifier(this._activeModifier);
				}
				attribute.AddModifier(modifierForProgress);
				this._activeModifier = modifierForProgress;
			}
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x0002AEF4 File Offset: 0x000290F4
		public void OnAdd(StatusEffect.Context context)
		{
			Attribute attribute = context.target.GetAllNullable<Attribute>().FirstOrDefault<Attribute>((Attribute a) => a.type == this._attributeType);
			if (attribute == null)
			{
				throw new Exception("Could not find attribute on " + context.target.name + " with type " + this._attributeType.name);
			}
			Attribute attribute2 = attribute;
			if (attribute2 == null)
			{
				return;
			}
			attribute2.AddModifier(this._lowModifier);
			this._activeModifier = this._lowModifier;
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x0002AF74 File Offset: 0x00029174
		public void OnRemove(StatusEffect.Context context)
		{
			Attribute attribute = context.target.GetAllNullable<Attribute>().FirstOrDefault<Attribute>((Attribute a) => a.type == this._attributeType);
			if (attribute == null)
			{
				return;
			}
			if (this._activeModifier != null)
			{
				attribute.RemoveModifier(this._activeModifier);
				this._activeModifier = null;
			}
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x0002AFC4 File Offset: 0x000291C4
		private Attribute.Modifier GetModifierForProgress(float progress)
		{
			if (progress >= this._highThreshold)
			{
				return this._highModifier;
			}
			if (progress >= this._mediumThreshold)
			{
				return this._mediumModifier;
			}
			return this._lowModifier;
		}

		// Token: 0x04000906 RID: 2310
		[SerializeField]
		private StringSO _attributeType;

		// Token: 0x04000907 RID: 2311
		[SerializeField]
		private Attribute.Modifier _lowModifier = new Attribute.Modifier();

		// Token: 0x04000908 RID: 2312
		[SerializeField]
		private Attribute.Modifier _mediumModifier = new Attribute.Modifier();

		// Token: 0x04000909 RID: 2313
		[SerializeField]
		private Attribute.Modifier _highModifier = new Attribute.Modifier();

		// Token: 0x0400090A RID: 2314
		[SerializeField]
		[Range(0f, 1f)]
		private float _mediumThreshold = 0.5f;

		// Token: 0x0400090B RID: 2315
		[SerializeField]
		[Range(0f, 1f)]
		private float _highThreshold = 0.75f;

		// Token: 0x0400090C RID: 2316
		private Attribute.Modifier _activeModifier;
	}
}
