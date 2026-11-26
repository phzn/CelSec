using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200010C RID: 268
public class SpawnPoint : MonoBehaviour
{
	// Token: 0x1700012F RID: 303
	// (get) Token: 0x06000768 RID: 1896 RVA: 0x000206C2 File Offset: 0x0001E8C2
	// (set) Token: 0x06000769 RID: 1897 RVA: 0x000206CA File Offset: 0x0001E8CA
	public StringSO spawnType { get; private set; }

	// Token: 0x17000130 RID: 304
	// (get) Token: 0x0600076A RID: 1898 RVA: 0x000206D3 File Offset: 0x0001E8D3
	// (set) Token: 0x0600076B RID: 1899 RVA: 0x000206DB File Offset: 0x0001E8DB
	public bool allowSpawningWhenVisible { get; private set; }
}
