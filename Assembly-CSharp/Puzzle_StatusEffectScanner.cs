using System;
using System.Collections.Generic;
using System.Linq;
using StatusEffects;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000DD RID: 221
public class Puzzle_StatusEffectScanner : MonoBehaviour
{
	// Token: 0x06000649 RID: 1609 RVA: 0x0001C0B0 File Offset: 0x0001A2B0
	public void Execute()
	{
		bool flag = false;
		switch (this._type)
		{
		case Puzzle_StatusEffectScanner.Type.All:
			flag = this._statusEffects.All<StatusEffect>((StatusEffect x) => this._effects.Select<StatusEffectHaver.EffectAndDuration, StatusEffect>((StatusEffectHaver.EffectAndDuration e) => e.effect).Contains(x));
			break;
		case Puzzle_StatusEffectScanner.Type.Any:
			flag = this._statusEffects.Any<StatusEffect>((StatusEffect x) => this._effects.Select<StatusEffectHaver.EffectAndDuration, StatusEffect>((StatusEffectHaver.EffectAndDuration e) => e.effect).Contains(x));
			break;
		case Puzzle_StatusEffectScanner.Type.None:
			flag = !this._statusEffects.Any<StatusEffect>((StatusEffect x) => this._effects.Select<StatusEffectHaver.EffectAndDuration, StatusEffect>((StatusEffectHaver.EffectAndDuration e) => e.effect).Contains(x));
			break;
		}
		if (flag)
		{
			Event<Void> onCorrect = this._OnCorrect;
			if (onCorrect == null)
			{
				return;
			}
			onCorrect.Invoke();
			return;
		}
		else
		{
			Event<Void> onIncorrect = this._OnIncorrect;
			if (onIncorrect == null)
			{
				return;
			}
			onIncorrect.Invoke();
			return;
		}
	}

	// Token: 0x04000543 RID: 1347
	[SerializeField]
	private List<StatusEffect> _statusEffects;

	// Token: 0x04000544 RID: 1348
	[SerializeField]
	private Puzzle_StatusEffectScanner.Type _type;

	// Token: 0x04000545 RID: 1349
	[SerializeField]
	private ListSO<StatusEffectHaver.EffectAndDuration> _effects;

	// Token: 0x04000546 RID: 1350
	[SerializeField]
	private Event<Void> _OnCorrect;

	// Token: 0x04000547 RID: 1351
	[SerializeField]
	private Event<Void> _OnIncorrect;

	// Token: 0x02000225 RID: 549
	public enum Type
	{
		// Token: 0x04000AE5 RID: 2789
		All,
		// Token: 0x04000AE6 RID: 2790
		Any,
		// Token: 0x04000AE7 RID: 2791
		None
	}
}
