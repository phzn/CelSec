using System;
using System.Collections.Generic;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000103 RID: 259
public class SlotsAndColor : ScriptableObject
{
	// Token: 0x17000123 RID: 291
	// (get) Token: 0x0600072A RID: 1834 RVA: 0x0001FC8D File Offset: 0x0001DE8D
	// (set) Token: 0x0600072B RID: 1835 RVA: 0x0001FC95 File Offset: 0x0001DE95
	public List<StringSO> slotNames { get; private set; }

	// Token: 0x17000124 RID: 292
	// (get) Token: 0x0600072C RID: 1836 RVA: 0x0001FC9E File Offset: 0x0001DE9E
	// (set) Token: 0x0600072D RID: 1837 RVA: 0x0001FCA6 File Offset: 0x0001DEA6
	public Color color { get; private set; }
}
