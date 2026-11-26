using System;
using StatusEffects;
using UnityEngine;

// Token: 0x020000BD RID: 189
public class OnPlayerEnterExit_AddRemoveStatusEffect : MonoBehaviour
{
	// Token: 0x06000595 RID: 1429 RVA: 0x0001995C File Offset: 0x00017B5C
	private void OnTriggerEnter2D(Collider2D other)
	{
		Entity entity;
		if (!other.TryGetEntity(out entity))
		{
			return;
		}
		if (entity.id.value != "Player")
		{
			return;
		}
		Action action;
		switch (this._type)
		{
		case OnPlayerEnterExit_AddRemoveStatusEffect.Type.Toggle_When_Touching:
			action = delegate
			{
				entity.Get<StatusEffectHaver>().SetToggleableStatusEffect(this._statusEffect, true);
			};
			break;
		case OnPlayerEnterExit_AddRemoveStatusEffect.Type.Add_Or_Extend_Unique_Timed:
			action = delegate
			{
				entity.Get<StatusEffectHaver>().AddOrExtendUniqueTimedStatusEffect(this._statusEffect, this._duration, this._maxDuration);
			};
			break;
		case OnPlayerEnterExit_AddRemoveStatusEffect.Type.Add_Timed_Stackable:
			action = delegate
			{
				entity.Get<StatusEffectHaver>().AddTimedStackableStatusEffect(this._statusEffect, this._duration);
			};
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		action();
	}

	// Token: 0x06000596 RID: 1430 RVA: 0x000199F8 File Offset: 0x00017BF8
	private void OnTriggerExit2D(Collider2D other)
	{
		if (this._type != OnPlayerEnterExit_AddRemoveStatusEffect.Type.Toggle_When_Touching)
		{
			return;
		}
		Entity entity;
		if (!other.TryGetEntity(out entity))
		{
			return;
		}
		if (entity.id.value != "Player")
		{
			return;
		}
		entity.Get<StatusEffectHaver>().SetToggleableStatusEffect(this._statusEffect, false);
	}

	// Token: 0x040004AA RID: 1194
	[SerializeField]
	private OnPlayerEnterExit_AddRemoveStatusEffect.Type _type;

	// Token: 0x040004AB RID: 1195
	[SerializeField]
	private StatusEffect _statusEffect;

	// Token: 0x040004AC RID: 1196
	[SerializeField]
	private float _duration;

	// Token: 0x040004AD RID: 1197
	[SerializeField]
	private float _maxDuration;

	// Token: 0x02000217 RID: 535
	public enum Type
	{
		// Token: 0x04000AC4 RID: 2756
		Toggle_When_Touching,
		// Token: 0x04000AC5 RID: 2757
		Add_Or_Extend_Unique_Timed,
		// Token: 0x04000AC6 RID: 2758
		Add_Timed_Stackable
	}
}
