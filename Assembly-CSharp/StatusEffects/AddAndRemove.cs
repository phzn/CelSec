using System;
using ExtEvents;
using UnityEngine;

namespace StatusEffects
{
	// Token: 0x02000189 RID: 393
	[Serializable]
	public class AddAndRemove : IStatusEffectAction
	{
		// Token: 0x06000A3D RID: 2621 RVA: 0x0002AB11 File Offset: 0x00028D11
		public void OnUpdate(StatusEffect.Context context)
		{
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x0002AB13 File Offset: 0x00028D13
		public void OnAdd(StatusEffect.Context context)
		{
			ExtEvent onAdd = this._OnAdd;
			if (onAdd == null)
			{
				return;
			}
			onAdd.Invoke();
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x0002AB25 File Offset: 0x00028D25
		public void OnRemove(StatusEffect.Context context)
		{
			ExtEvent onRemove = this._OnRemove;
			if (onRemove == null)
			{
				return;
			}
			onRemove.Invoke();
		}

		// Token: 0x040008F6 RID: 2294
		[SerializeField]
		private ExtEvent _OnAdd;

		// Token: 0x040008F7 RID: 2295
		[SerializeField]
		private ExtEvent _OnRemove;
	}
}
