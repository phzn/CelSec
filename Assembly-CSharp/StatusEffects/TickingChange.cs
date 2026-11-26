using System;
using System.Collections.Generic;
using ExtEvents;
using MEC;
using UnityEngine;

namespace StatusEffects
{
	// Token: 0x0200018B RID: 395
	[Serializable]
	public class TickingChange : IStatusEffectAction
	{
		// Token: 0x06000A45 RID: 2629 RVA: 0x0002ABC2 File Offset: 0x00028DC2
		public void OnUpdate(StatusEffect.Context context)
		{
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x0002ABC4 File Offset: 0x00028DC4
		public void OnAdd(StatusEffect.Context context)
		{
			this._handle = Timing.RunCoroutine(this.DoTickingChange().CancelWith(context.target));
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x0002ABE3 File Offset: 0x00028DE3
		public void OnRemove(StatusEffect.Context context)
		{
			this._handle.IsRunning = false;
		}

		// Token: 0x06000A48 RID: 2632 RVA: 0x0002ABF1 File Offset: 0x00028DF1
		private IEnumerator<float> DoTickingChange()
		{
			for (;;)
			{
				ExtEvent onTick = this._OnTick;
				if (onTick != null)
				{
					onTick.Invoke();
				}
				yield return Timing.WaitForSeconds(this._tickInterval);
			}
			yield break;
		}

		// Token: 0x040008FC RID: 2300
		[SerializeField]
		private float _tickInterval = 1f;

		// Token: 0x040008FD RID: 2301
		[SerializeField]
		private ExtEvent _OnTick;

		// Token: 0x040008FE RID: 2302
		private CoroutineHandle _handle;
	}
}
