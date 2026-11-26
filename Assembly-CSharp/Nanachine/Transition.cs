using System;
using UnityEngine;

namespace Nanachine
{
	// Token: 0x020001A5 RID: 421
	[Serializable]
	public class Transition : MonoBehaviour
	{
		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000AC5 RID: 2757 RVA: 0x0002C9F6 File Offset: 0x0002ABF6
		// (set) Token: 0x06000AC6 RID: 2758 RVA: 0x0002C9FE File Offset: 0x0002ABFE
		public Condition condition { get; private set; }

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000AC7 RID: 2759 RVA: 0x0002CA07 File Offset: 0x0002AC07
		// (set) Token: 0x06000AC8 RID: 2760 RVA: 0x0002CA0F File Offset: 0x0002AC0F
		public State nextState { get; private set; }

		// Token: 0x06000AC9 RID: 2761 RVA: 0x0002CA18 File Offset: 0x0002AC18
		private void OnStateSet()
		{
			if (this.nextState == null)
			{
				return;
			}
			base.gameObject.name = "Transition_" + this.nextState.name.Replace("State_", "");
		}
	}
}
