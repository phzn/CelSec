using System;
using System.Collections.Generic;
using System.Linq;
using MEC;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000108 RID: 264
public class SpawnDirectorSimple : MonoBehaviour, ILoggable
{
	// Token: 0x17000129 RID: 297
	// (get) Token: 0x0600074B RID: 1867 RVA: 0x000202C4 File Offset: 0x0001E4C4
	// (set) Token: 0x0600074C RID: 1868 RVA: 0x000202CC File Offset: 0x0001E4CC
	public bool debugMessages { get; private set; }

	// Token: 0x0600074D RID: 1869 RVA: 0x000202D5 File Offset: 0x0001E4D5
	private void OnEnable()
	{
		Timing.RunCoroutine(this.HandleContinousSpawning().CancelWith(base.gameObject), base.gameObject);
	}

	// Token: 0x0600074E RID: 1870 RVA: 0x000202F4 File Offset: 0x0001E4F4
	private void OnDisable()
	{
		Timing.KillCoroutines(base.gameObject);
	}

	// Token: 0x0600074F RID: 1871 RVA: 0x00020302 File Offset: 0x0001E502
	private IEnumerator<float> HandleContinousSpawning()
	{
		yield return Timing.WaitForSeconds(0.1f);
		for (;;)
		{
			float num = Random.Range(this._delayBetweenSpawnsMinMax.x, this._delayBetweenSpawnsMinMax.y) * Mathf.Pow(this._spawnIntervalMultiplierDecreasePerWave.value, this._currentWave.value);
			yield return Timing.WaitForSeconds(num);
			if ((float)this._spawnedMonsters.Count >= this._maxMonstersOnMap.value)
			{
				yield return Timing.WaitUntilTrue(() => (float)this._spawnedMonsters.Count < this._maxMonstersOnMap.value);
			}
			else if (this._playerIsBeingRaped.value)
			{
				yield return Timing.WaitUntilFalse(() => this._playerIsBeingRaped.value);
			}
			else
			{
				Event<Void> onSpawnStarted = this.OnSpawnStarted;
				if (onSpawnStarted != null)
				{
					onSpawnStarted.Invoke();
				}
				yield return Timing.WaitForSeconds(this._spawnTime * (float)this._spawnedSpawners.Count * this._spawnTimeMultiplierPerSpawner);
				Event<Void> onSpawn = this.OnSpawn;
				if (onSpawn != null)
				{
					onSpawn.Invoke();
				}
				this.GetWeightedRandomSpawnCard().spawnPrefab.InstantiateAt(base.transform.position);
			}
		}
		yield break;
	}

	// Token: 0x06000750 RID: 1872 RVA: 0x00020314 File Offset: 0x0001E514
	private SimpleSpawnCard GetWeightedRandomSpawnCard()
	{
		int currentWaveInt = (int)this._currentWave.value;
		List<SimpleSpawnCard> list = this._spawnCards.Where<SimpleSpawnCard>((SimpleSpawnCard card) => (card.minWave == 0 || currentWaveInt >= card.minWave) && (card.maxWave == 0 || currentWaveInt <= card.maxWave)).ToList<SimpleSpawnCard>();
		if (!list.Any<SimpleSpawnCard>())
		{
			this.Log(string.Format("No valid spawn cards for current wave: {0}.", currentWaveInt), "GetWeightedRandomSpawnCard");
			return null;
		}
		float num = list.Sum<SimpleSpawnCard>((SimpleSpawnCard spawnCard) => spawnCard.spawnWeight);
		float num2 = Random.Range(0f, num);
		foreach (SimpleSpawnCard simpleSpawnCard in list)
		{
			if (num2 < simpleSpawnCard.spawnWeight)
			{
				return simpleSpawnCard;
			}
			num2 -= simpleSpawnCard.spawnWeight;
		}
		throw new Exception("This should never be reached");
	}

	// Token: 0x04000633 RID: 1587
	[SerializeField]
	private Vector2 _delayBetweenSpawnsMinMax = Vector2.zero;

	// Token: 0x04000634 RID: 1588
	[SerializeField]
	private FloatRef _maxMonstersOnMap;

	// Token: 0x04000635 RID: 1589
	[SerializeField]
	private FloatRef _spawnIntervalMultiplierDecreasePerWave;

	// Token: 0x04000636 RID: 1590
	[SerializeField]
	private float _spawnTime = 0.2f;

	// Token: 0x04000637 RID: 1591
	[SerializeField]
	private float _spawnTimeMultiplierPerSpawner = 0.34f;

	// Token: 0x04000638 RID: 1592
	[SerializeField]
	private List<SimpleSpawnCard> _spawnCards;

	// Token: 0x04000639 RID: 1593
	[SerializeField]
	private ListSO<GameObject> _spawnedMonsters;

	// Token: 0x0400063A RID: 1594
	[SerializeField]
	private RuntimeListSO<GameObject> _spawnedSpawners;

	// Token: 0x0400063B RID: 1595
	[SerializeField]
	private Vector2SO _playerPosition;

	// Token: 0x0400063C RID: 1596
	[SerializeField]
	private FloatRef _currentWave;

	// Token: 0x0400063D RID: 1597
	[SerializeField]
	private BoolSO _playerIsBeingRaped;

	// Token: 0x0400063F RID: 1599
	[SerializeField]
	private Event<Void> OnActivate;

	// Token: 0x04000640 RID: 1600
	[SerializeField]
	private Event<Void> OnDeactivate;

	// Token: 0x04000641 RID: 1601
	[SerializeField]
	private Event<Void> OnSpawnStarted;

	// Token: 0x04000642 RID: 1602
	[SerializeField]
	private Event<Void> OnSpawn;

	// Token: 0x04000643 RID: 1603
	private bool _wasActiveLastFrame;
}
