using System;
using System.Collections.Generic;
using MEC;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000092 RID: 146
public class IdleWander : MonoBehaviour
{
	// Token: 0x06000478 RID: 1144 RVA: 0x00015950 File Offset: 0x00013B50
	private void OnEnable()
	{
		this._wanderDestination.value = this._pathfindingOrigin.transform.position;
		this._wanderCoroutine = Timing.RunCoroutine(this._DoWander().CancelWith(base.gameObject));
	}

	// Token: 0x06000479 RID: 1145 RVA: 0x0001598E File Offset: 0x00013B8E
	private void OnDisable()
	{
		Timing.KillCoroutines(this._wanderCoroutine);
	}

	// Token: 0x0600047A RID: 1146 RVA: 0x0001599C File Offset: 0x00013B9C
	private IEnumerator<float> _DoWander()
	{
		for (;;)
		{
			int num = Random.Range(-this._maxDistance, this._maxDistance);
			this._wanderDestination.value = this._wanderDestination.value.Copy(new float?(this._wanderDestination.value.x + (float)num), new float?(this._pathfindingOrigin.transform.position.y));
			float num2 = Random.Range((float)this._minIdleTime, (float)this._maxIdleTime);
			yield return Timing.WaitForSeconds(num2);
		}
		yield break;
	}

	// Token: 0x040003BD RID: 957
	[SerializeField]
	private GameObject _pathfindingOrigin;

	// Token: 0x040003BE RID: 958
	[SerializeField]
	private Vector2Ref _wanderDestination;

	// Token: 0x040003BF RID: 959
	[SerializeField]
	private int _minIdleTime = 1;

	// Token: 0x040003C0 RID: 960
	[SerializeField]
	private int _maxIdleTime = 10;

	// Token: 0x040003C1 RID: 961
	[SerializeField]
	private int _maxDistance = 5;

	// Token: 0x040003C2 RID: 962
	private CoroutineHandle _wanderCoroutine;
}
