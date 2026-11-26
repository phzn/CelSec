using System;
using UnityEngine;

namespace Nanachine
{
	// Token: 0x0200019A RID: 410
	[Serializable]
	public class Condition : MonoBehaviour
	{
		// Token: 0x06000A98 RID: 2712 RVA: 0x0002C193 File Offset: 0x0002A393
		public virtual bool Check()
		{
			return true;
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x0002C196 File Offset: 0x0002A396
		public virtual void OnParentStateEnter()
		{
		}
	}
}
