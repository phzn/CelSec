using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000FB RID: 251
[CreateAssetMenu(fileName = "SexSequence_", menuName = "Other/SexSequence")]
public class SexSequence : ScriptableObject
{
	// Token: 0x17000119 RID: 281
	// (get) Token: 0x060006F9 RID: 1785 RVA: 0x0001F2D9 File Offset: 0x0001D4D9
	// (set) Token: 0x060006FA RID: 1786 RVA: 0x0001F2E1 File Offset: 0x0001D4E1
	public List<SexSequencePart> parts { get; private set; }

	// Token: 0x1700011A RID: 282
	// (get) Token: 0x060006FB RID: 1787 RVA: 0x0001F2EA File Offset: 0x0001D4EA
	// (set) Token: 0x060006FC RID: 1788 RVA: 0x0001F2F2 File Offset: 0x0001D4F2
	public bool loopsIndefinitely { get; private set; }
}
