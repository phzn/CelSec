using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000046 RID: 70
[CreateAssetMenu(fileName = "SexAct", menuName = "ScriptableObjects/SexAct", order = 1)]
public class SexAct : ScriptableObject
{
	// Token: 0x1700004C RID: 76
	// (get) Token: 0x06000226 RID: 550 RVA: 0x0000B525 File Offset: 0x00009725
	// (set) Token: 0x06000227 RID: 551 RVA: 0x0000B52D File Offset: 0x0000972D
	public int positionId { get; private set; }

	// Token: 0x1700004D RID: 77
	// (get) Token: 0x06000228 RID: 552 RVA: 0x0000B536 File Offset: 0x00009736
	// (set) Token: 0x06000229 RID: 553 RVA: 0x0000B53E File Offset: 0x0000973E
	public List<SexAct.Segment> segments { get; private set; }

	// Token: 0x020001CF RID: 463
	[Serializable]
	public class Segment
	{
		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000B75 RID: 2933 RVA: 0x0002DBBA File Offset: 0x0002BDBA
		// (set) Token: 0x06000B76 RID: 2934 RVA: 0x0002DBC2 File Offset: 0x0002BDC2
		public float animationSpeed { get; private set; } = 1f;

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000B77 RID: 2935 RVA: 0x0002DBCB File Offset: 0x0002BDCB
		// (set) Token: 0x06000B78 RID: 2936 RVA: 0x0002DBD3 File Offset: 0x0002BDD3
		public float duration { get; private set; } = 5f;

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000B79 RID: 2937 RVA: 0x0002DBDC File Offset: 0x0002BDDC
		// (set) Token: 0x06000B7A RID: 2938 RVA: 0x0002DBE4 File Offset: 0x0002BDE4
		public bool isCreampie { get; private set; }
	}
}
