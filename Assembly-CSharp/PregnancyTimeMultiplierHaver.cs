using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000D4 RID: 212
public class PregnancyTimeMultiplierHaver : MonoBehaviour
{
	// Token: 0x170000F9 RID: 249
	// (get) Token: 0x06000623 RID: 1571 RVA: 0x0001B8B2 File Offset: 0x00019AB2
	// (set) Token: 0x06000624 RID: 1572 RVA: 0x0001B8BA File Offset: 0x00019ABA
	public FloatGONew currentGO { get; private set; }

	// Token: 0x170000FA RID: 250
	// (get) Token: 0x06000625 RID: 1573 RVA: 0x0001B8C3 File Offset: 0x00019AC3
	// (set) Token: 0x06000626 RID: 1574 RVA: 0x0001B8D5 File Offset: 0x00019AD5
	public float current
	{
		get
		{
			return this.currentGO.runtimeSO.value;
		}
		set
		{
			this.currentGO.runtimeSO.value = value;
		}
	}
}
