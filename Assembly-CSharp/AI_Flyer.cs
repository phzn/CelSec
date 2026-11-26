using System;
using System.Collections.Generic;
using System.Linq;
using MEC;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000010 RID: 16
public class AI_Flyer : MonoBehaviour
{
	// Token: 0x0600006C RID: 108 RVA: 0x00003EF1 File Offset: 0x000020F1
	private void OnEnable()
	{
		this._authoredSpeed = this._agent.speed;
		Timing.CallPeriodically(float.PositiveInfinity, this._updateFrequency.value, new Action(this.UpdatePathfinding), base.gameObject, null);
	}

	// Token: 0x0600006D RID: 109 RVA: 0x00003F2D File Offset: 0x0000212D
	private void FixedUpdate()
	{
		if (this._hardOrdinaryPursuit)
		{
			this._agent.speed = (DifficultyManager.IsHard ? (this._authoredSpeed * DifficultyManager.Tuning.chaseSpeed) : this._authoredSpeed);
		}
	}

	// Token: 0x0600006E RID: 110 RVA: 0x00003F62 File Offset: 0x00002162
	private void OnDisable()
	{
		if (this._hardOrdinaryPursuit)
		{
			this._agent.speed = this._authoredSpeed;
		}
		Timing.KillCoroutines(base.gameObject);
	}

	// Token: 0x0600006F RID: 111 RVA: 0x00003F8C File Offset: 0x0000218C
	private void UpdatePathfinding()
	{
		if (this._blockers.Any<BoolSO>((BoolSO x) => x.value))
		{
			this._agent.ClearDestination();
			return;
		}
		this._agent.SetDestination(this._target.value + Vector2.up * this._heightOffset);
	}

	// Token: 0x04000080 RID: 128
	[SerializeField]
	private float _heightOffset = 0.5f;

	// Token: 0x04000081 RID: 129
	[SerializeField]
	private bool _hardOrdinaryPursuit;

	// Token: 0x04000082 RID: 130
	private float _authoredSpeed;

	// Token: 0x04000083 RID: 131
	[SerializeField]
	private Vector2SO _target;

	// Token: 0x04000084 RID: 132
	[SerializeField]
	private NavMeshAgent2D _agent;

	// Token: 0x04000085 RID: 133
	[SerializeField]
	private FloatRef _updateFrequency;

	// Token: 0x04000086 RID: 134
	[SerializeField]
	private List<BoolSO> _blockers;
}
