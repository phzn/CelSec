using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200015F RID: 351
[RequireComponent(typeof(Collider2D))]
public class FootstepSurface : MonoBehaviour
{
	// Token: 0x17000177 RID: 375
	// (get) Token: 0x0600096A RID: 2410 RVA: 0x000266D5 File Offset: 0x000248D5
	// (set) Token: 0x0600096B RID: 2411 RVA: 0x000266DD File Offset: 0x000248DD
	public AudioEffectSO footstepSFX { get; private set; }
}
