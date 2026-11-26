using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000106 RID: 262
[CreateAssetMenu]
internal class SpawnCard : SerializedScriptableObject
{
	// Token: 0x17000125 RID: 293
	// (get) Token: 0x06000739 RID: 1849 RVA: 0x0001FE8F File Offset: 0x0001E08F
	// (set) Token: 0x0600073A RID: 1850 RVA: 0x0001FE97 File Offset: 0x0001E097
	public float weight { get; private set; }

	// Token: 0x17000126 RID: 294
	// (get) Token: 0x0600073B RID: 1851 RVA: 0x0001FEA0 File Offset: 0x0001E0A0
	// (set) Token: 0x0600073C RID: 1852 RVA: 0x0001FEA8 File Offset: 0x0001E0A8
	public int earliestWave { get; private set; }

	// Token: 0x17000127 RID: 295
	// (get) Token: 0x0600073D RID: 1853 RVA: 0x0001FEB1 File Offset: 0x0001E0B1
	// (set) Token: 0x0600073E RID: 1854 RVA: 0x0001FEB9 File Offset: 0x0001E0B9
	public List<StringSO> spawnTypes { get; private set; }

	// Token: 0x0600073F RID: 1855 RVA: 0x0001FEC4 File Offset: 0x0001E0C4
	private void OnValidate()
	{
		this._tiers.ForEach(delegate(SpawnCard.Tier tier)
		{
			tier.SetCost(this._baseCost);
		});
		for (int i = 0; i < this._tiers.Count; i++)
		{
			for (int j = 0; j < i; j++)
			{
				this._tiers[i].SetCost(this._tiers[i].cost * 6);
			}
		}
	}

	// Token: 0x06000740 RID: 1856 RVA: 0x0001FF30 File Offset: 0x0001E130
	public SpawnCard.Tier GetHighestAffordableTier(float credits)
	{
		return (from x in this._tiers
			where (float)x.cost <= credits
			orderby x.cost descending
			select x).FirstOrDefault<SpawnCard.Tier>();
	}

	// Token: 0x0400062C RID: 1580
	[SerializeField]
	private List<SpawnCard.Tier> _tiers;

	// Token: 0x0400062F RID: 1583
	[SerializeField]
	private int _baseCost;

	// Token: 0x0200023B RID: 571
	[Serializable]
	public class Tier
	{
		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000CD5 RID: 3285 RVA: 0x000305EB File Offset: 0x0002E7EB
		// (set) Token: 0x06000CD6 RID: 3286 RVA: 0x000305F3 File Offset: 0x0002E7F3
		public GameObject entity { get; private set; }

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000CD7 RID: 3287 RVA: 0x000305FC File Offset: 0x0002E7FC
		// (set) Token: 0x06000CD8 RID: 3288 RVA: 0x00030604 File Offset: 0x0002E804
		public int cost { get; private set; }

		// Token: 0x06000CD9 RID: 3289 RVA: 0x0003060D File Offset: 0x0002E80D
		public void SetCost(int inCost)
		{
			this.cost = inCost;
		}
	}
}
