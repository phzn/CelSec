using System;
using UnityEngine;

// Token: 0x02000109 RID: 265
[Serializable]
public class SimpleSpawnCard
{
	// Token: 0x1700012A RID: 298
	// (get) Token: 0x06000754 RID: 1876 RVA: 0x00020469 File Offset: 0x0001E669
	// (set) Token: 0x06000755 RID: 1877 RVA: 0x00020471 File Offset: 0x0001E671
	public GameObject spawnPrefab { get; private set; }

	// Token: 0x1700012B RID: 299
	// (get) Token: 0x06000756 RID: 1878 RVA: 0x0002047A File Offset: 0x0001E67A
	// (set) Token: 0x06000757 RID: 1879 RVA: 0x00020482 File Offset: 0x0001E682
	public int minWave { get; private set; }

	// Token: 0x1700012C RID: 300
	// (get) Token: 0x06000758 RID: 1880 RVA: 0x0002048B File Offset: 0x0001E68B
	// (set) Token: 0x06000759 RID: 1881 RVA: 0x00020493 File Offset: 0x0001E693
	public int maxWave { get; private set; }

	// Token: 0x1700012D RID: 301
	// (get) Token: 0x0600075A RID: 1882 RVA: 0x0002049C File Offset: 0x0001E69C
	// (set) Token: 0x0600075B RID: 1883 RVA: 0x000204A4 File Offset: 0x0001E6A4
	public float spawnWeight { get; private set; } = 1f;
}
