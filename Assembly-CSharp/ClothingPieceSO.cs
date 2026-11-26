using System;
using System.Collections.Generic;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000031 RID: 49
[CreateAssetMenu(menuName = "ClothingPiece", fileName = "ClothingPiece_")]
public class ClothingPieceSO : ScriptableObject
{
	// Token: 0x17000024 RID: 36
	// (get) Token: 0x06000131 RID: 305 RVA: 0x0000776B File Offset: 0x0000596B
	// (set) Token: 0x06000132 RID: 306 RVA: 0x00007773 File Offset: 0x00005973
	public StringSO layer { get; private set; }

	// Token: 0x17000025 RID: 37
	// (get) Token: 0x06000133 RID: 307 RVA: 0x0000777C File Offset: 0x0000597C
	// (set) Token: 0x06000134 RID: 308 RVA: 0x00007784 File Offset: 0x00005984
	public List<StringSO> parts { get; private set; }
}
