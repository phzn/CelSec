using System;
using UnityEngine;

// Token: 0x0200003A RID: 58
[Serializable]
public class Force : IForce
{
	// Token: 0x060001C3 RID: 451 RVA: 0x00008EC1 File Offset: 0x000070C1
	public Force(Vector2 velocity)
	{
		this.velocity = velocity;
	}

	// Token: 0x17000041 RID: 65
	// (get) Token: 0x060001C4 RID: 452 RVA: 0x00008ED0 File Offset: 0x000070D0
	// (set) Token: 0x060001C5 RID: 453 RVA: 0x00008ED8 File Offset: 0x000070D8
	public Vector2 velocity { get; set; }
}
