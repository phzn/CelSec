using System;
using UnityEngine;

// Token: 0x02000052 RID: 82
[CreateAssetMenu(menuName = "DialogueCharacterData")]
public class DialogueCharacterData : ScriptableObject
{
	// Token: 0x17000056 RID: 86
	// (get) Token: 0x0600027D RID: 637 RVA: 0x0000DD5C File Offset: 0x0000BF5C
	// (set) Token: 0x0600027E RID: 638 RVA: 0x0000DD64 File Offset: 0x0000BF64
	public CharacterID id { get; private set; }
}
