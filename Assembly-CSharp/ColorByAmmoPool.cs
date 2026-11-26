using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000033 RID: 51
[Serializable]
public class ColorByAmmoPool
{
	// Token: 0x17000026 RID: 38
	// (get) Token: 0x0600013A RID: 314 RVA: 0x0000784F File Offset: 0x00005A4F
	// (set) Token: 0x0600013B RID: 315 RVA: 0x00007857 File Offset: 0x00005A57
	public Color color { get; private set; }

	// Token: 0x17000027 RID: 39
	// (get) Token: 0x0600013C RID: 316 RVA: 0x00007860 File Offset: 0x00005A60
	// (set) Token: 0x0600013D RID: 317 RVA: 0x00007868 File Offset: 0x00005A68
	public FloatSO ammoPool { get; private set; }
}
