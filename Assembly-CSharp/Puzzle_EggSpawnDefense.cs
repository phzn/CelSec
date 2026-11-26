using System;
using System.Collections.Generic;
using System.Linq;
using MEC;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000171 RID: 369
public class Puzzle_EggSpawnDefense : MonoBehaviour
{
	// Token: 0x060009B0 RID: 2480 RVA: 0x000279F6 File Offset: 0x00025BF6
	private void OnValidate()
	{
		this._eggSacks = base.transform.GetComponentsInChildren<EggSackComponent>(true).ToList<EggSackComponent>();
	}

	// Token: 0x060009B1 RID: 2481 RVA: 0x00027A0F File Offset: 0x00025C0F
	public void StartSpawning()
	{
		Event<Void> puzzleStart = this._PuzzleStart;
		if (puzzleStart != null)
		{
			puzzleStart.Invoke();
		}
		Timing.RunCoroutine(this._HandleSpawning().CancelWith(base.gameObject));
	}

	// Token: 0x060009B2 RID: 2482 RVA: 0x00027A39 File Offset: 0x00025C39
	public IEnumerator<float> _HandleSpawning()
	{
		float currentDelay = this._delayBetweenSpawns;
		foreach (EggSackComponent eggSackComponent in this._eggSacks)
		{
			eggSackComponent.TriggerSpawn();
			IEnumerator<float> wait = DifficultyTiming.Wait(currentDelay, () => DifficultyTiming.EggFactor);
			while (wait.MoveNext())
			{
				float num = wait.Current;
				yield return num;
			}
			currentDelay *= this._delayMultiplierPerSpawn;
			wait = null;
		}
		List<EggSackComponent>.Enumerator enumerator = default(List<EggSackComponent>.Enumerator);
		yield return Timing.WaitForSeconds(this._delayAfterLastSpawn);
		Event<Void> spawningDone = this._SpawningDone;
		if (spawningDone != null)
		{
			spawningDone.Invoke();
		}
		yield break;
		yield break;
	}

	// Token: 0x0400083E RID: 2110
	[SerializeField]
	private float _delayBetweenSpawns;

	// Token: 0x0400083F RID: 2111
	[SerializeField]
	private float _delayMultiplierPerSpawn = 0.98f;

	// Token: 0x04000840 RID: 2112
	[SerializeField]
	private float _delayAfterLastSpawn = 3f;

	// Token: 0x04000841 RID: 2113
	[SerializeField]
	private List<EggSackComponent> _eggSacks;

	// Token: 0x04000842 RID: 2114
	[SerializeField]
	private Event<Void> _PuzzleStart;

	// Token: 0x04000843 RID: 2115
	[SerializeField]
	private Event<Void> _SpawningDone;
}
