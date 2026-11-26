using System;
using UnityEngine;

// Token: 0x020000A6 RID: 166
[Serializable]
public class KnockbackRequest
{
	// Token: 0x170000C6 RID: 198
	// (get) Token: 0x060004DB RID: 1243 RVA: 0x000167FB File Offset: 0x000149FB
	// (set) Token: 0x060004DC RID: 1244 RVA: 0x00016803 File Offset: 0x00014A03
	public Vector2 force { get; private set; }

	// Token: 0x060004DD RID: 1245 RVA: 0x0001680C File Offset: 0x00014A0C
	public KnockbackRequest(Vector2 force)
	{
		this.force = force;
	}
}
