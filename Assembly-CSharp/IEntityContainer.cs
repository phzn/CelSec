using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000093 RID: 147
public interface IEntityContainer
{
	// Token: 0x170000B2 RID: 178
	// (get) Token: 0x0600047C RID: 1148
	IReadOnlyList<Entity> entities { get; }

	// Token: 0x170000B3 RID: 179
	// (get) Token: 0x0600047D RID: 1149
	GameObject gameObject { get; }

	// Token: 0x170000B4 RID: 180
	// (get) Token: 0x0600047E RID: 1150
	bool isFull { get; }

	// Token: 0x0600047F RID: 1151
	void Assign(Entity entity);

	// Token: 0x06000480 RID: 1152
	void Unassign(Entity entity);
}
