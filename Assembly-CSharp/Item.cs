using System;
using Sirenix.OdinInspector;
using UnityEngine;

// Token: 0x020000A3 RID: 163
[CreateAssetMenu(menuName = "Item/Base")]
public class Item : SerializedScriptableObject
{
	// Token: 0x170000BE RID: 190
	// (get) Token: 0x060004C7 RID: 1223 RVA: 0x0001679E File Offset: 0x0001499E
	// (set) Token: 0x060004C8 RID: 1224 RVA: 0x000167A6 File Offset: 0x000149A6
	public string prettyName { get; private set; }

	// Token: 0x170000BF RID: 191
	// (get) Token: 0x060004C9 RID: 1225 RVA: 0x000167AF File Offset: 0x000149AF
	// (set) Token: 0x060004CA RID: 1226 RVA: 0x000167B7 File Offset: 0x000149B7
	public Item.Type type { get; private set; }

	// Token: 0x170000C0 RID: 192
	// (get) Token: 0x060004CB RID: 1227 RVA: 0x000167C0 File Offset: 0x000149C0
	// (set) Token: 0x060004CC RID: 1228 RVA: 0x000167C8 File Offset: 0x000149C8
	public int value { get; private set; }

	// Token: 0x170000C1 RID: 193
	// (get) Token: 0x060004CD RID: 1229 RVA: 0x000167D1 File Offset: 0x000149D1
	// (set) Token: 0x060004CE RID: 1230 RVA: 0x000167D9 File Offset: 0x000149D9
	public string description { get; private set; }

	// Token: 0x170000C2 RID: 194
	// (get) Token: 0x060004CF RID: 1231 RVA: 0x000167E2 File Offset: 0x000149E2
	// (set) Token: 0x060004D0 RID: 1232 RVA: 0x000167EA File Offset: 0x000149EA
	public Sprite sprite { get; private set; }

	// Token: 0x02000209 RID: 521
	public enum Type
	{
		// Token: 0x04000A92 RID: 2706
		Food,
		// Token: 0x04000A93 RID: 2707
		Medical,
		// Token: 0x04000A94 RID: 2708
		Weapon,
		// Token: 0x04000A95 RID: 2709
		Apparel,
		// Token: 0x04000A96 RID: 2710
		Key
	}
}
