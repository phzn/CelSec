using System;
using System.Collections.Generic;
using MEC;
using Nanachine;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200005F RID: 95
public class State_FlyTowards : State
{
	// Token: 0x060002E5 RID: 741 RVA: 0x0000FEA4 File Offset: 0x0000E0A4
	public override void OnEnter()
	{
		this._agent.acceleration = this._speedAcceleration;
		this._pursuitStateActive = true;
		this.RefreshSpeed();
		float positiveInfinity = float.PositiveInfinity;
		float value = this._updateFrequency.value;
		GameObject gameObject = base.gameObject;
		Timing.CallPeriodically(positiveInfinity, value, new Action(this.UpdatePosition), gameObject, null);
		Timing.CallPeriodically(float.PositiveInfinity, this._erraticUpdateFrequency, delegate
		{
			this._erraticOffset = Random.insideUnitCircle * this._erraticAmount;
		}, base.gameObject, null);
	}

	// Token: 0x060002E6 RID: 742 RVA: 0x0000FF1E File Offset: 0x0000E11E
	private void RefreshSpeed()
	{
		this._agent.speed = ((this._hardOrdinaryPursuit && DifficultyManager.IsHard) ? (this._speedMax * DifficultyManager.Tuning.chaseSpeed) : this._speedMax);
	}

	// Token: 0x060002E7 RID: 743 RVA: 0x0000FF53 File Offset: 0x0000E153
	public override void OnFixedUpdate()
	{
		if (this._pursuitStateActive)
		{
			this.RefreshSpeed();
		}
	}

	// Token: 0x060002E8 RID: 744 RVA: 0x0000FF63 File Offset: 0x0000E163
	public override void OnExit()
	{
		this._pursuitStateActive = false;
		this._agent.ClearDestination();
		Timing.KillCoroutines(base.gameObject);
	}

	// Token: 0x060002E9 RID: 745 RVA: 0x0000FF83 File Offset: 0x0000E183
	private void OnDisable()
	{
		this._pursuitStateActive = false;
		this._agent.ClearDestination();
		Timing.KillCoroutines(base.gameObject);
	}

	// Token: 0x060002EA RID: 746 RVA: 0x0000FFA4 File Offset: 0x0000E1A4
	private void UpdatePosition()
	{
		Vector2 vector = this._destination.value + Vector2.up * this._heightOffset + this._erraticOffset;
		this._agent.SetDestination(vector);
	}

	// Token: 0x040002B8 RID: 696
	[SerializeField]
	private float _speedAcceleration;

	// Token: 0x040002B9 RID: 697
	[SerializeField]
	private float _speedMax;

	// Token: 0x040002BA RID: 698
	[SerializeField]
	private bool _hardOrdinaryPursuit;

	// Token: 0x040002BB RID: 699
	private bool _pursuitStateActive;

	// Token: 0x040002BC RID: 700
	[SerializeField]
	private float _heightOffset = 0.5f;

	// Token: 0x040002BD RID: 701
	[SerializeField]
	private float _erraticUpdateFrequency = 1f;

	// Token: 0x040002BE RID: 702
	[SerializeField]
	private float _erraticAmount = 1f;

	// Token: 0x040002BF RID: 703
	[SerializeField]
	private Vector2SO _destination;

	// Token: 0x040002C0 RID: 704
	[SerializeField]
	private NavMeshAgent2D _agent;

	// Token: 0x040002C1 RID: 705
	[SerializeField]
	private FloatRef _updateFrequency;

	// Token: 0x040002C2 RID: 706
	[SerializeField]
	private List<BoolSO> _blockers;

	// Token: 0x040002C3 RID: 707
	private Vector2 _erraticOffset;
}
