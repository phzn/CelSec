using System;
using System.Collections.Generic;
using System.Linq;
using QuickLog;
using Sirenix.OdinInspector;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000107 RID: 263
[CreateAssetMenu]
internal class SpawnCategory : SerializedScriptableObject, ISelfValidator, ILoggable
{
	// Token: 0x17000128 RID: 296
	// (get) Token: 0x06000743 RID: 1859 RVA: 0x0001FFA0 File Offset: 0x0001E1A0
	// (set) Token: 0x06000744 RID: 1860 RVA: 0x0001FFA8 File Offset: 0x0001E1A8
	public bool debugMessages { get; private set; }

	// Token: 0x06000745 RID: 1861 RVA: 0x0001FFB4 File Offset: 0x0001E1B4
	public SpawnCard GetWeightedRandomSpawnCard(int currentWave, List<StringSO> availableSpawnTypes)
	{
		this.Log(string.Format("Getting weighted random spawn card for wave {0} and spawn types: '{1}'", currentWave, string.Join(", ", availableSpawnTypes.Select<StringSO, string>((StringSO x) => x.value))), "GetWeightedRandomSpawnCard");
		if (availableSpawnTypes.Count <= 0)
		{
			this.Log("No available spawn types, returning no spawn card", "GetWeightedRandomSpawnCard");
			return null;
		}
		IEnumerable<SpawnCard> validSpawnCards = this.GetValidSpawnCards(currentWave, availableSpawnTypes);
		if (validSpawnCards.Count<SpawnCard>() <= 0)
		{
			this.Log(string.Format("No valid spawn cards for wave {0} and spawn types: '{1}', returning no spawn card", currentWave, string.Join(", ", availableSpawnTypes.Select<StringSO, string>((StringSO x) => x.value))), "GetWeightedRandomSpawnCard");
			return null;
		}
		float num = validSpawnCards.Sum<SpawnCard>((SpawnCard x) => x.weight);
		float num2 = Random.Range(0f, num);
		this.Log(string.Format("Rolled {0} from 0-{1}", num2, num), "GetWeightedRandomSpawnCard");
		foreach (SpawnCard spawnCard in validSpawnCards)
		{
			if (num2 <= spawnCard.weight)
			{
				this.Log(string.Format("{0} was less than {1}", num2, spawnCard.weight), "GetWeightedRandomSpawnCard");
				return spawnCard;
			}
			this.Log(string.Format("{0} was not less than {1}, subtracting {2} weight {3} from {4} ({5})", new object[]
			{
				num2,
				spawnCard.weight,
				spawnCard.name,
				spawnCard.weight,
				num2,
				string.Format("{0} - {1} = {2}", num2, spawnCard.weight, num2 - spawnCard.weight)
			}), "GetWeightedRandomSpawnCard");
			num2 -= spawnCard.weight;
		}
		throw new Exception("This should never be reached. Programming error!");
	}

	// Token: 0x06000746 RID: 1862 RVA: 0x000201E8 File Offset: 0x0001E3E8
	public SpawnCard GetHighestAffordableCard(float credits)
	{
		return this.allSpawnCards.OrderByDescending<SpawnCard, int>((SpawnCard x) => x.GetHighestAffordableTier(credits).cost).FirstOrDefault<SpawnCard>();
	}

	// Token: 0x06000747 RID: 1863 RVA: 0x0002021E File Offset: 0x0001E41E
	public float CalculateWeight(int currentWave, List<StringSO> availableSpawnTypes)
	{
		return this.GetValidSpawnCards(currentWave, availableSpawnTypes).Sum<SpawnCard>((SpawnCard x) => x.weight);
	}

	// Token: 0x06000748 RID: 1864 RVA: 0x0002024C File Offset: 0x0001E44C
	private IEnumerable<SpawnCard> GetValidSpawnCards(int currentWave, List<StringSO> availableSpawnTypes)
	{
		return from x in this.allSpawnCards
			where x.earliestWave <= currentWave
			where availableSpawnTypes.Any<StringSO>((StringSO availableSpawnType) => x.spawnTypes.Contains(availableSpawnType))
			select x;
	}

	// Token: 0x06000749 RID: 1865 RVA: 0x00020295 File Offset: 0x0001E495
	public void Validate(SelfValidationResult result)
	{
		if (this.allSpawnCards.Count <= 0)
		{
			result.AddError("A SpawnCategory MUST have at least one element!");
		}
	}

	// Token: 0x04000631 RID: 1585
	[SerializeField]
	private List<SpawnCard> allSpawnCards = new List<SpawnCard>();
}
