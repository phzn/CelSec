using System;
using UnityEngine;

// Token: 0x02000028 RID: 40
[CreateAssetMenu]
public class CharacterID : ScriptableObject
{
	// Token: 0x17000015 RID: 21
	// (get) Token: 0x060000E8 RID: 232 RVA: 0x0000629A File Offset: 0x0000449A
	// (set) Token: 0x060000E9 RID: 233 RVA: 0x000062A2 File Offset: 0x000044A2
	public new string name { get; private set; }

	// Token: 0x17000016 RID: 22
	// (get) Token: 0x060000EA RID: 234 RVA: 0x000062AB File Offset: 0x000044AB
	// (set) Token: 0x060000EB RID: 235 RVA: 0x000062B3 File Offset: 0x000044B3
	public Color color { get; private set; }
}
