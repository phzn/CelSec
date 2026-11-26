using System;
using System.Collections.Generic;
using System.Linq;
using MEC;
using QuickLog;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.AI;
using WorkflowSO;

// Token: 0x02000066 RID: 102
public class EntitySpawner : MonoBehaviour, ILoggable, ISelfValidator
{
	// Token: 0x17000072 RID: 114
	// (get) Token: 0x06000312 RID: 786 RVA: 0x00010848 File Offset: 0x0000EA48
	// (set) Token: 0x06000313 RID: 787 RVA: 0x00010850 File Offset: 0x0000EA50
	public List<GameObject> spawnedEntities { get; private set; } = new List<GameObject>();

	// Token: 0x17000073 RID: 115
	// (get) Token: 0x06000314 RID: 788 RVA: 0x00010859 File Offset: 0x0000EA59
	// (set) Token: 0x06000315 RID: 789 RVA: 0x00010861 File Offset: 0x0000EA61
	public bool debugMessages { get; private set; }

	// Token: 0x06000316 RID: 790 RVA: 0x0001086A File Offset: 0x0000EA6A
	public void SetSurvivalOwner(Event_EnemySpawning owner)
	{
		this._survivalOwner = owner;
	}

	// Token: 0x06000317 RID: 791 RVA: 0x00010873 File Offset: 0x0000EA73
	public void ClearSurvivalOwner(Event_EnemySpawning owner)
	{
		if (this._survivalOwner == owner)
		{
			this._survivalOwner = null;
		}
	}

	// Token: 0x17000074 RID: 116
	// (get) Token: 0x06000318 RID: 792 RVA: 0x0001088A File Offset: 0x0000EA8A
	private float SpawnWaitFactor
	{
		get
		{
			if (!(this._survivalOwner != null) || !DifficultyManager.IsHard)
			{
				return 1f;
			}
			return DifficultyManager.Tuning.survivalSpawnInterval;
		}
	}

	// Token: 0x17000075 RID: 117
	// (get) Token: 0x06000319 RID: 793 RVA: 0x000108B1 File Offset: 0x0000EAB1
	public bool allSpawnedEntitiesAreDead
	{
		get
		{
			this.spawnedEntities.RemoveAll((GameObject x) => x == null);
			return this.spawnedEntities.Count <= 0;
		}
	}

	// Token: 0x0600031A RID: 794 RVA: 0x000108EF File Offset: 0x0000EAEF
	private void OnEnable()
	{
		this._handle = Timing.RunCoroutine(this._Spawning().CancelWith(base.gameObject));
	}

	// Token: 0x0600031B RID: 795 RVA: 0x0001090D File Offset: 0x0000EB0D
	private void OnDisable()
	{
		Timing.KillCoroutines(this._handle);
		this._survivalOwner = null;
	}

	// Token: 0x0600031C RID: 796 RVA: 0x00010922 File Offset: 0x0000EB22
	private void Update()
	{
		this.spawnedEntities.RemoveAll((GameObject x) => x == null);
	}

	// Token: 0x0600031D RID: 797 RVA: 0x0001094F File Offset: 0x0000EB4F
	private IEnumerator<float> _Spawning()
	{
		float num = Random.Range(0f, this._spawnInterval);
		if (this._survivalOwner == null)
		{
			yield return Timing.WaitForSeconds(num);
		}
		else
		{
			IEnumerator<float> wait = DifficultyTiming.Wait(num, () => this.SpawnWaitFactor);
			while (wait.MoveNext())
			{
				float num2 = wait.Current;
				yield return num2;
			}
			wait = null;
		}
		this.Log(string.Format("Starting spawning entities with max count: {0}, spawn radius: ({1}, {2}), interval: {3}s", new object[] { this._maxEntities, this._spawnRadiusX, this._spawnRadiusY, this._spawnInterval }), "_Spawning");
		for (;;)
		{
			this.Log(string.Format("Waiting for spawned entities to be less than {0}... (Current count: {1})", this._maxEntities, this.spawnedEntities.Count), "_Spawning");
			yield return Timing.WaitUntilTrue(() => this.spawnedEntities.Count < this._maxEntities);
			Vector3 vector = new Vector3(Random.Range(-this._spawnRadiusX, this._spawnRadiusX), Random.Range(-this._spawnRadiusY, this._spawnRadiusY), 0f);
			Vector3 vector2 = base.transform.position + vector;
			NavMeshHit navMeshHit;
			if (this._ensureSpawnedOnNavMesh && !NavMesh.SamplePosition(vector2, out navMeshHit, 1f, -1))
			{
				this.Log(string.Format("Spawn position {0} is not on NavMesh, retrying...", vector2), "_Spawning");
				yield return float.NegativeInfinity;
			}
			else
			{
				GameObject gameObject = Object.Instantiate<GameObject>(this._entityPrefab, vector2, Quaternion.identity);
				this.spawnedEntities.Add(gameObject);
				Event<Void> onSpawn = this._onSpawn;
				if (onSpawn != null)
				{
					onSpawn.Invoke();
				}
				this.Log(string.Format("Spawned '{0}' at {1}", gameObject.name, vector2), "_Spawning");
				if (this._survivalOwner == null)
				{
					yield return Timing.WaitForSeconds(this._spawnInterval);
				}
				else
				{
					IEnumerator<float> wait = DifficultyTiming.Wait(this._spawnInterval, () => this.SpawnWaitFactor);
					while (wait.MoveNext())
					{
						float num3 = wait.Current;
						yield return num3;
					}
					wait = null;
				}
			}
		}
		yield break;
	}

	// Token: 0x0600031E RID: 798 RVA: 0x00010960 File Offset: 0x0000EB60
	public void KillAll()
	{
		foreach (GameObject gameObject in this.spawnedEntities)
		{
			if (gameObject != null)
			{
				List<Damageable> list;
				if (gameObject.Entity().TryGetAll<Damageable>(out list))
				{
					list.First<Damageable>().Kill();
				}
				else
				{
					Object.Destroy(gameObject);
				}
			}
		}
		this.spawnedEntities.Clear();
	}

	// Token: 0x0600031F RID: 799 RVA: 0x000109E4 File Offset: 0x0000EBE4
	private void OnDrawGizmos()
	{
		Gizmos.color = Color.red;
		Vector3 vector = new Vector3(this._spawnRadiusX * 2f, this._spawnRadiusY * 2f, 0.1f);
		Gizmos.DrawWireCube(base.transform.position, vector);
	}

	// Token: 0x06000320 RID: 800 RVA: 0x00010A30 File Offset: 0x0000EC30
	public void Validate(SelfValidationResult result)
	{
		if (!(this._entityPrefab == null))
		{
			return;
		}
		string name = base.name;
		int length = name.Length;
		int num = base.name.LastIndexOf('_') + 1;
		int num2 = length - num;
		if (name.Substring(num, num2) == "BASE")
		{
			return;
		}
		result.AddError("_entityPrefab is required.");
	}

	// Token: 0x040002DD RID: 733
	[SerializeField]
	private int _maxEntities = 1;

	// Token: 0x040002DE RID: 734
	[SerializeField]
	private float _spawnRadiusX = 5f;

	// Token: 0x040002DF RID: 735
	[SerializeField]
	private float _spawnRadiusY = 5f;

	// Token: 0x040002E0 RID: 736
	[SerializeField]
	private float _spawnInterval = 10f;

	// Token: 0x040002E1 RID: 737
	[SerializeField]
	private bool _ensureSpawnedOnNavMesh = true;

	// Token: 0x040002E2 RID: 738
	[Space]
	[SerializeField]
	private GameObject _entityPrefab;

	// Token: 0x040002E5 RID: 741
	[SerializeField]
	private CoroutineHandle _handle;

	// Token: 0x040002E6 RID: 742
	[SerializeField]
	private Event<Void> _onSpawn;

	// Token: 0x040002E7 RID: 743
	private Event_EnemySpawning _survivalOwner;
}
