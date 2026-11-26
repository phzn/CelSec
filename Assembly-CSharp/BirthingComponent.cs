using System;
using System.Collections.Generic;
using System.Linq;
using MEC;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200001D RID: 29
public class BirthingComponent : MonoBehaviour, ILoggable
{
	// Token: 0x1700000B RID: 11
	// (get) Token: 0x060000A9 RID: 169 RVA: 0x00004E69 File Offset: 0x00003069
	// (set) Token: 0x060000AA RID: 170 RVA: 0x00004E71 File Offset: 0x00003071
	public bool debugMessages { get; private set; }

	// Token: 0x1700000C RID: 12
	// (get) Token: 0x060000AB RID: 171 RVA: 0x00004E7A File Offset: 0x0000307A
	private bool canGiveBirth
	{
		get
		{
			return this._blockers.All<BoolSO>((BoolSO x) => !x.value);
		}
	}

	// Token: 0x060000AC RID: 172 RVA: 0x00004EA6 File Offset: 0x000030A6
	public void StartGivingBirth(GameObject enemyToBirthPrefab)
	{
		Timing.RunCoroutine(this._DoBirthing(enemyToBirthPrefab).CancelWith(base.gameObject));
	}

	// Token: 0x060000AD RID: 173 RVA: 0x00004EC0 File Offset: 0x000030C0
	private IEnumerator<float> _DoBirthing(GameObject enemyToBirthPrefab)
	{
		if (!this.canGiveBirth)
		{
			this.Log("Cannot start birthing '" + enemyToBirthPrefab.name + "' because of blockers. Waiting until birth is allowed...", "_DoBirthing");
			yield return Timing.WaitUntilTrue(() => this.canGiveBirth);
		}
		this.Log("Birth start: " + enemyToBirthPrefab.name, "_DoBirthing");
		GameObject childGameObject = Object.Instantiate<GameObject>(enemyToBirthPrefab, default(Vector3), Quaternion.identity);
		childGameObject.SetActive(false);
		this._playerIsBirthing.value = true;
		Event<Entity> onBirthStart = this._onBirthStart;
		if (onBirthStart != null)
		{
			onBirthStart.Invoke(childGameObject.Entity());
		}
		yield return Timing.WaitForSeconds(this._birthingDuration);
		this.Log("Birth done: " + enemyToBirthPrefab.name, "_DoBirthing");
		this._playerIsBirthing.value = false;
		Vector3 vector = base.transform.position + base.transform.up * this._birthingOffset;
		childGameObject.transform.position = vector;
		childGameObject.SetActive(true);
		Event<Entity> onBirthEnd = this._onBirthEnd;
		if (onBirthEnd != null)
		{
			onBirthEnd.Invoke(childGameObject.Entity());
		}
		yield break;
	}

	// Token: 0x040000CE RID: 206
	[SerializeField]
	private float _birthingDuration = 5f;

	// Token: 0x040000CF RID: 207
	[SerializeField]
	private float _birthingOffset = 0.3f;

	// Token: 0x040000D0 RID: 208
	[SerializeField]
	private BoolSO _playerIsBirthing;

	// Token: 0x040000D1 RID: 209
	[SerializeField]
	private Event<Entity> _onBirthStart;

	// Token: 0x040000D2 RID: 210
	[SerializeField]
	private Event<Entity> _onBirthEnd;

	// Token: 0x040000D3 RID: 211
	[SerializeField]
	private List<BoolSO> _blockers;
}
