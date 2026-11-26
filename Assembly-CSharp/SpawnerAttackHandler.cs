using System;
using System.Collections.Generic;
using MEC;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200010B RID: 267
public class SpawnerAttackHandler : MonoBehaviour, ILoggable
{
	// Token: 0x1700012E RID: 302
	// (get) Token: 0x06000761 RID: 1889 RVA: 0x0002062E File Offset: 0x0001E82E
	// (set) Token: 0x06000762 RID: 1890 RVA: 0x00020636 File Offset: 0x0001E836
	public bool debugMessages { get; private set; }

	// Token: 0x06000763 RID: 1891 RVA: 0x0002063F File Offset: 0x0001E83F
	private void OnEnable()
	{
		Timing.RunCoroutine(this.HandleContinousAttacking().CancelWith(base.gameObject), base.gameObject);
	}

	// Token: 0x06000764 RID: 1892 RVA: 0x0002065E File Offset: 0x0001E85E
	private void OnDisable()
	{
		Timing.KillCoroutines(base.gameObject);
	}

	// Token: 0x06000765 RID: 1893 RVA: 0x0002066C File Offset: 0x0001E86C
	private IEnumerator<float> HandleContinousAttacking()
	{
		this.Log("Waiting for wanted level to be greater than 0", "HandleContinousAttacking");
		yield return Timing.WaitUntilTrue(() => this._currentWantedLevel.value >= 1f);
		this.Log(string.Format("Starting continuous attacking of spawners after initial delay of '{0}' seconds", this._initialDelay), "HandleContinousAttacking");
		yield return Timing.WaitForSeconds(this._initialDelay);
		for (;;)
		{
			for (int i = 0; i < this._attackRetries; i++)
			{
				AttackableSpawner random = this._allSpawners.GetRandom<AttackableSpawner>();
				if (random.canBeAttacked)
				{
					this.Log(string.Format("Attacking spawner '{0}' (retry {1}/{2})", random.name, i + 1, this._attackRetries), "HandleContinousAttacking");
					random.StartAttack();
					break;
				}
			}
			this.Log(string.Format("Waiting for {0} seconds before next attack", this._secondsBetweenAttacks * Mathf.Pow(this._attackIntervalMultiplierDecresePerWave, this._currentWantedLevel.value - 1f)), "HandleContinousAttacking");
			yield return Timing.WaitForSeconds(this._secondsBetweenAttacks * Mathf.Pow(this._attackIntervalMultiplierDecresePerWave, this._currentWantedLevel.value - 1f));
		}
		yield break;
	}

	// Token: 0x0400064C RID: 1612
	[SerializeField]
	private RuntimeListSO<AttackableSpawner> _allSpawners;

	// Token: 0x0400064D RID: 1613
	[SerializeField]
	private float _secondsBetweenAttacks = 10f;

	// Token: 0x0400064E RID: 1614
	[SerializeField]
	private float _attackIntervalMultiplierDecresePerWave = 0.9f;

	// Token: 0x0400064F RID: 1615
	[SerializeField]
	private float _initialDelay = 2f;

	// Token: 0x04000650 RID: 1616
	[SerializeField]
	private int _attackRetries = 2;

	// Token: 0x04000651 RID: 1617
	[SerializeField]
	private FloatSO _currentWantedLevel;
}
