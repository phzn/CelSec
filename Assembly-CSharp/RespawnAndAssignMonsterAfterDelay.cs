using System;
using System.Collections.Generic;
using MEC;
using UnityEngine;

// Token: 0x020000E6 RID: 230
[RequireComponent(typeof(IEntityContainer))]
public class RespawnAndAssignMonsterAfterDelay : MonoBehaviour
{
	// Token: 0x06000690 RID: 1680 RVA: 0x0001D13B File Offset: 0x0001B33B
	private void Awake()
	{
		this._container = base.GetComponent<IEntityContainer>();
	}

	// Token: 0x06000691 RID: 1681 RVA: 0x0001D149 File Offset: 0x0001B349
	private void Start()
	{
		Timing.RunCoroutine(this._SpawnNewMonsterAfterDelay());
		this.SpawnAndAssignNewMonster();
	}

	// Token: 0x06000692 RID: 1682 RVA: 0x0001D15D File Offset: 0x0001B35D
	private IEnumerator<float> _SpawnNewMonsterAfterDelay()
	{
		for (;;)
		{
			yield return Timing.WaitUntilTrue(new Func<bool>(this.IsEmpty));
			yield return Timing.WaitForSeconds(this._timeToRespawn);
			if (this.IsEmpty())
			{
				this.SpawnAndAssignNewMonster();
			}
			yield return float.NegativeInfinity;
		}
		yield break;
	}

	// Token: 0x06000693 RID: 1683 RVA: 0x0001D16C File Offset: 0x0001B36C
	private void SpawnAndAssignNewMonster()
	{
		Entity entity = this._monsterToSpawn.Instantiate().Entity();
		this._container.Assign(entity);
	}

	// Token: 0x06000694 RID: 1684 RVA: 0x0001D196 File Offset: 0x0001B396
	private bool IsEmpty()
	{
		return this._container.entities.Count == 0;
	}

	// Token: 0x04000588 RID: 1416
	[SerializeField]
	private GameObject _monsterToSpawn;

	// Token: 0x04000589 RID: 1417
	[SerializeField]
	private float _timeToRespawn = 180f;

	// Token: 0x0400058A RID: 1418
	private IEntityContainer _container;
}
