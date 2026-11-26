using System;
using ExtEvents;
using UnityEngine;
using WorkflowSO;

namespace StatusEffects
{
	// Token: 0x0200018A RID: 394
	[Serializable]
	public class OvertimeChange : IStatusEffectAction
	{
		// Token: 0x06000A41 RID: 2625 RVA: 0x0002AB40 File Offset: 0x00028D40
		public void OnUpdate(StatusEffect.Context context)
		{
			float num = this._changeAmount * Time.deltaTime;
			if (this._hardPlayerStimulation && DifficultyManager.IsHard && num > 0f)
			{
				if (this._stimulationBlocked != null && this._stimulationBlocked.value)
				{
					return;
				}
				num *= DifficultyManager.Tuning.stimulationGain;
			}
			ExtEvent<float> onFrame = this._OnFrame;
			if (onFrame == null)
			{
				return;
			}
			onFrame.Invoke(num);
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x0002ABAB File Offset: 0x00028DAB
		public void OnAdd(StatusEffect.Context context)
		{
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x0002ABAD File Offset: 0x00028DAD
		public void OnRemove(StatusEffect.Context context)
		{
		}

		// Token: 0x040008F8 RID: 2296
		[SerializeField]
		private float _changeAmount = 1f;

		// Token: 0x040008F9 RID: 2297
		[SerializeField]
		private ExtEvent<float> _OnFrame;

		// Token: 0x040008FA RID: 2298
		[SerializeField]
		private bool _hardPlayerStimulation;

		// Token: 0x040008FB RID: 2299
		[SerializeField]
		private BoolSO _stimulationBlocked;
	}
}
