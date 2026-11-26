using System;
using System.Collections.Generic;
using System.Linq;
using MEC;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200006F RID: 111
public class Event_EnemySpawning : MonoBehaviour, ILoggable
{
	// Token: 0x17000091 RID: 145
	// (get) Token: 0x06000375 RID: 885 RVA: 0x000114EF File Offset: 0x0000F6EF
	// (set) Token: 0x06000376 RID: 886 RVA: 0x000114F7 File Offset: 0x0000F6F7
	public bool debugMessages { get; private set; }

	// Token: 0x06000377 RID: 887 RVA: 0x00011500 File Offset: 0x0000F700
	public void StartEvent()
	{
		if (this._handle.IsRunning)
		{
			return;
		}
		this._handle = Timing.RunCoroutine(this._DoEvent().CancelWith(base.gameObject));
	}

	// Token: 0x06000378 RID: 888 RVA: 0x0001152C File Offset: 0x0000F72C
	public void CancelEvent()
	{
		Timing.KillCoroutines(this._handle);
		if (this._waves == null)
		{
			return;
		}
		foreach (EntitySpawner entitySpawner in from x in this._waves.Where<Event_EnemySpawning.Wave>((Event_EnemySpawning.Wave x) => ((x != null) ? x.spawners : null) != null).SelectMany<Event_EnemySpawning.Wave, EntitySpawner>((Event_EnemySpawning.Wave x) => x.spawners)
			where x != null
			select x)
		{
			entitySpawner.ClearSurvivalOwner(this);
			GameObject gameObject = entitySpawner.gameObject;
			if (gameObject != null)
			{
				gameObject.SetActive(false);
			}
			entitySpawner.KillAll();
		}
	}

	// Token: 0x06000379 RID: 889 RVA: 0x00011610 File Offset: 0x0000F810
	private void OnDisable()
	{
		if (!this._hardTimedSurvival)
		{
			return;
		}
		Timing.KillCoroutines(this._handle);
		if (this._waves == null)
		{
			return;
		}
		foreach (EntitySpawner entitySpawner in from s in this._waves.Where<Event_EnemySpawning.Wave>((Event_EnemySpawning.Wave w) => ((w != null) ? w.spawners : null) != null).SelectMany<Event_EnemySpawning.Wave, EntitySpawner>((Event_EnemySpawning.Wave w) => w.spawners)
			where s != null
			select s)
		{
			entitySpawner.ClearSurvivalOwner(this);
			if (this._hardTimedSurvival)
			{
				entitySpawner.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x0600037A RID: 890 RVA: 0x000116FC File Offset: 0x0000F8FC
	private IEnumerator<float> _DoEvent()
	{
		string text = "Starting enemy spawning event with {0} spawners.";
		List<Event_EnemySpawning.Wave> waves = this._waves;
		this.Log(string.Format(text, (waves != null) ? waves.Count : 0), "_DoEvent");
		Event<Void> onEventStart = this._OnEventStart;
		if (onEventStart != null)
		{
			onEventStart.Invoke();
		}
		yield return Timing.WaitForSeconds(this._startDelay);
		Event<Void> onSpawningStart = this._OnSpawningStart;
		if (onSpawningStart != null)
		{
			onSpawningStart.Invoke();
		}
		foreach (Event_EnemySpawning.Wave wave in this._waves)
		{
			foreach (EntitySpawner entitySpawner in wave.spawners)
			{
				if (this._hardTimedSurvival)
				{
					entitySpawner.SetSurvivalOwner(this);
				}
				entitySpawner.gameObject.SetActive(true);
			}
			this.Log(string.Format("Spawning wave with {0} spawners for {1} seconds.", wave.spawners.Count, wave.duration), "_DoEvent");
			if (!this._hardTimedSurvival)
			{
				yield return Timing.WaitForSeconds(wave.duration);
			}
			else
			{
				IEnumerator<float> wait = DifficultyTiming.Wait(wave.duration, () => DifficultyTiming.WaveFactor);
				while (wait.MoveNext())
				{
					float num = wait.Current;
					yield return num;
				}
				wait = null;
			}
			foreach (EntitySpawner entitySpawner2 in wave.spawners)
			{
				entitySpawner2.ClearSurvivalOwner(this);
				entitySpawner2.gameObject.SetActive(false);
			}
			wave = null;
		}
		List<Event_EnemySpawning.Wave>.Enumerator enumerator = default(List<Event_EnemySpawning.Wave>.Enumerator);
		Event<Void> onSpawningStop = this._OnSpawningStop;
		if (onSpawningStop != null)
		{
			onSpawningStop.Invoke();
		}
		this.Log("Spawning stopped. Waiting for all spawned entities to die.", "_DoEvent");
		yield return Timing.WaitUntilTrue(() => this._waves.SelectMany<Event_EnemySpawning.Wave, EntitySpawner>((Event_EnemySpawning.Wave x) => x.spawners).All<EntitySpawner>((EntitySpawner x) => x.allSpawnedEntitiesAreDead));
		this.Log("All spawned entities are dead. Event won.", "_DoEvent");
		Event<Void> onEventWon = this._OnEventWon;
		if (onEventWon != null)
		{
			onEventWon.Invoke();
		}
		yield return Timing.WaitForSeconds(this._endDelay);
		this.Log(string.Format("Event won. Waiting for {0} seconds before stopping the event.", this._endDelay), "_DoEvent");
		Event<Void> onEventStop = this._OnEventStop;
		if (onEventStop != null)
		{
			onEventStop.Invoke();
		}
		yield break;
		yield break;
	}

	// Token: 0x04000308 RID: 776
	[SerializeField]
	private bool _hardTimedSurvival;

	// Token: 0x04000309 RID: 777
	[SerializeField]
	private float _startDelay = 1f;

	// Token: 0x0400030A RID: 778
	[SerializeField]
	private float _endDelay = 1f;

	// Token: 0x0400030B RID: 779
	[SerializeField]
	private List<Event_EnemySpawning.Wave> _waves;

	// Token: 0x0400030C RID: 780
	[SerializeField]
	private Event<Void> _OnEventStart;

	// Token: 0x0400030D RID: 781
	[SerializeField]
	private Event<Void> _OnSpawningStart;

	// Token: 0x0400030E RID: 782
	[SerializeField]
	private Event<Void> _OnSpawningStop;

	// Token: 0x0400030F RID: 783
	[SerializeField]
	private Event<Void> _OnEventWon;

	// Token: 0x04000310 RID: 784
	[SerializeField]
	private Event<Void> _OnEventStop;

	// Token: 0x04000312 RID: 786
	private CoroutineHandle _handle;

	// Token: 0x020001EF RID: 495
	[Serializable]
	public class Wave
	{
		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000BE5 RID: 3045 RVA: 0x0002E8D9 File Offset: 0x0002CAD9
		// (set) Token: 0x06000BE6 RID: 3046 RVA: 0x0002E8E1 File Offset: 0x0002CAE1
		public float duration { get; private set; } = 10f;

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000BE7 RID: 3047 RVA: 0x0002E8EA File Offset: 0x0002CAEA
		// (set) Token: 0x06000BE8 RID: 3048 RVA: 0x0002E8F2 File Offset: 0x0002CAF2
		public List<EntitySpawner> spawners { get; private set; }
	}
}
