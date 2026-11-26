using System;
using UnityEngine;

// Token: 0x020000C1 RID: 193
public class PawnEyeColorSO : ScriptableObject
{
	// Token: 0x170000E3 RID: 227
	// (get) Token: 0x060005AC RID: 1452 RVA: 0x00019C82 File Offset: 0x00017E82
	// (set) Token: 0x060005AD RID: 1453 RVA: 0x00019C8A File Offset: 0x00017E8A
	public Color irisBase { get; private set; }

	// Token: 0x170000E4 RID: 228
	// (get) Token: 0x060005AE RID: 1454 RVA: 0x00019C93 File Offset: 0x00017E93
	// (set) Token: 0x060005AF RID: 1455 RVA: 0x00019C9B File Offset: 0x00017E9B
	public Color irisLower { get; private set; }

	// Token: 0x170000E5 RID: 229
	// (get) Token: 0x060005B0 RID: 1456 RVA: 0x00019CA4 File Offset: 0x00017EA4
	// (set) Token: 0x060005B1 RID: 1457 RVA: 0x00019CAC File Offset: 0x00017EAC
	public Color irisUpper { get; private set; }

	// Token: 0x170000E6 RID: 230
	// (get) Token: 0x060005B2 RID: 1458 RVA: 0x00019CB5 File Offset: 0x00017EB5
	// (set) Token: 0x060005B3 RID: 1459 RVA: 0x00019CBD File Offset: 0x00017EBD
	public Color pupil { get; private set; }
}
