using System;
using System.Collections.Generic;
using System.Linq;
using MEC;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200010A RID: 266
public class SpawnDirector_Scrap : MonoBehaviour
{
	// Token: 0x0600075D RID: 1885 RVA: 0x000204C0 File Offset: 0x0001E6C0
	private void Start()
	{
		Timing.CallDelayed(0f, new Action(this.SpawnCards));
	}

	// Token: 0x0600075E RID: 1886 RVA: 0x000204DC File Offset: 0x0001E6DC
	private void SpawnCards()
	{
		foreach (GameObject gameObject in this._spawnSlots)
		{
			if (Random.value >= this._skipChance)
			{
				int num = Random.Range(1, this._maxSpawns + 1);
				for (int i = 0; i < num; i++)
				{
					Object.Instantiate<GameObject>(this.GetWeightedRandomSpawnCard(this._spawnCards).prefab, gameObject.transform.position, Quaternion.identity);
				}
			}
		}
	}

	// Token: 0x0600075F RID: 1887 RVA: 0x00020574 File Offset: 0x0001E774
	private SpawnDirector_Scrap.SpawnCard GetWeightedRandomSpawnCard(List<SpawnDirector_Scrap.SpawnCard> spawnCards)
	{
		float num = spawnCards.Sum<SpawnDirector_Scrap.SpawnCard>((SpawnDirector_Scrap.SpawnCard spawnCard) => spawnCard.weight);
		float num2 = Random.Range(0f, num);
		foreach (SpawnDirector_Scrap.SpawnCard spawnCard2 in spawnCards)
		{
			if (num2 < spawnCard2.weight)
			{
				return spawnCard2;
			}
			num2 -= spawnCard2.weight;
		}
		throw new Exception("This should never be reached");
	}

	// Token: 0x04000648 RID: 1608
	[SerializeField]
	private ListSO<GameObject> _spawnSlots;

	// Token: 0x04000649 RID: 1609
	[SerializeField]
	private List<SpawnDirector_Scrap.SpawnCard> _spawnCards;

	// Token: 0x0400064A RID: 1610
	[SerializeField]
	private float _skipChance = 0.33f;

	// Token: 0x0400064B RID: 1611
	[SerializeField]
	private int _maxSpawns = 1;

	// Token: 0x02000245 RID: 581
	[Serializable]
	public class SpawnCard
	{
		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000CF8 RID: 3320 RVA: 0x00030940 File Offset: 0x0002EB40
		// (set) Token: 0x06000CF9 RID: 3321 RVA: 0x00030948 File Offset: 0x0002EB48
		public GameObject prefab { get; private set; }

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000CFA RID: 3322 RVA: 0x00030951 File Offset: 0x0002EB51
		// (set) Token: 0x06000CFB RID: 3323 RVA: 0x00030959 File Offset: 0x0002EB59
		public float weight { get; private set; } = 1f;
	}
}
