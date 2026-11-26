using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using MEC;
using UnityEngine;
using UnityEngine.AI;
using WorkflowSO;

// Token: 0x0200000F RID: 15
public class AI_Dog : MonoBehaviour, IKnockbackable
{
	// Token: 0x17000005 RID: 5
	// (get) Token: 0x06000060 RID: 96 RVA: 0x000037CC File Offset: 0x000019CC
	private bool isGrounded
	{
		get
		{
			return Physics2D.OverlapCircleAll(this._groundCheckCollider.bounds.center, this._groundCheckCollider.radius, LayerMask.GetMask(new string[] { "Collision" }) | LayerMask.GetMask(new string[] { "Platform" })).Length != 0;
		}
	}

	// Token: 0x06000061 RID: 97 RVA: 0x0000382C File Offset: 0x00001A2C
	private void OnEnable()
	{
		this._path = new NavMeshPath();
		this._speedWithVariation = this._speed + Random.Range(-this._speedVariation, this._speedVariation);
		Timing.CallPeriodically(float.PositiveInfinity, this._updateFrequency.value, new Action(this.<OnEnable>g__UpdatePath|38_0), base.gameObject, null);
	}

	// Token: 0x06000062 RID: 98 RVA: 0x0000388C File Offset: 0x00001A8C
	private void OnDisable()
	{
		Timing.KillCoroutines(base.gameObject);
	}

	// Token: 0x06000063 RID: 99 RVA: 0x0000389C File Offset: 0x00001A9C
	private void FixedUpdate()
	{
		this._currentKnockbackVelocity = Vector2.MoveTowards(this._currentKnockbackVelocity, Vector2.zero, this._knockbackFalloff * Time.fixedDeltaTime);
		if (this._path.corners.Length < 2)
		{
			return;
		}
		if (this._blockers.Any<BoolSO>((BoolSO x) => x.value))
		{
			this._rigidbody.velocity = this._rigidbody.velocity.Copy(new float?(0f), null);
			return;
		}
		Vector2 vector = this._pathfindOrigin.DirTo(this._path.corners[1]);
		if (this.isGrounded)
		{
			if (vector.y > this._jumpCutoff && !this._isOnJumpCooldown)
			{
				Timing.RunCoroutineSingleton(this._Jump(), base.gameObject, this.GetHashCode().ToString() + "_Jump", SingletonBehavior.Abort);
			}
			else
			{
				Timing.KillCoroutines(base.gameObject, this.GetHashCode().ToString() + "_Jump");
			}
		}
		float num = Mathf.Sign(vector.x);
		if (Mathf.Abs(vector.x) < this._requiredXAmountForMovement)
		{
			num = 0f;
		}
		bool flag = (this._rigidbody.velocity.x > 0f && num < 0f) || (this._rigidbody.velocity.x < 0f && num > 0f);
		float num2 = (flag ? this._brakeSpeed : this._accelerationSpeed);
		float num3 = num * this._speedWithVariation;
		if (this._hardOrdinaryPursuit && DifficultyManager.IsHard)
		{
			num3 *= DifficultyManager.Tuning.chaseSpeed;
		}
		float num4 = Mathf.MoveTowards(this._rigidbody.velocity.x, num3, num2 * Time.fixedDeltaTime);
		Vector2 vector2 = this._rigidbody.velocity.Copy(new float?(num4), null);
		Vector2 vector3 = Vector2.right * this._currentKnockbackVelocity.x;
		Vector2 vector4 = this.CalculateSeparationForce();
		this._rigidbody.velocity = vector2 + vector3 + vector4;
		if (vector.y < this._dropdownCutoff)
		{
			this.Entity().gameObject.layer = LayerMask.NameToLayer("Character_Ground_NoPlatform");
		}
		else
		{
			this.Entity().gameObject.layer = LayerMask.NameToLayer("Character_Ground");
		}
		this._lastValidPosition = this.Entity().position;
		bool flag2 = flag || num == 0f;
		bool flag3 = !flag2 && num != 0f;
		if (flag2 && !this._isBraking)
		{
			this._OnBrake.Invoke();
		}
		if (flag3 && !this._isRunning)
		{
			this._OnRunStart.Invoke();
		}
		this._isBraking = flag2;
		this._isRunning = flag3;
	}

	// Token: 0x06000064 RID: 100 RVA: 0x00003B9C File Offset: 0x00001D9C
	private IEnumerator<float> _Jump()
	{
		yield return Timing.WaitForSeconds(this._jumpDelay);
		Rigidbody2D rigidbody = this._rigidbody;
		Vector2 velocity = this._rigidbody.velocity;
		float? num = new float?(this._jumpForce);
		rigidbody.velocity = velocity.Copy(null, num);
		Timing.DoDelayDo(this._jumpCooldown, delegate
		{
			this._isOnJumpCooldown = true;
		}, delegate
		{
			this._isOnJumpCooldown = false;
		}, base.gameObject, this.GetHashCode().ToString() + "JumpCooldown", SingletonBehavior.Overwrite);
		yield break;
	}

	// Token: 0x06000065 RID: 101 RVA: 0x00003BAC File Offset: 0x00001DAC
	public void Knockback(KnockbackRequest dto)
	{
		this._currentKnockbackVelocity = dto.force * this._knockbackMultiplier;
		Rigidbody2D rigidbody = this._rigidbody;
		Vector2 velocity = this._rigidbody.velocity;
		float? num = new float?(this._currentKnockbackVelocity.y);
		rigidbody.velocity = velocity.Copy(null, num);
	}

	// Token: 0x06000066 RID: 102 RVA: 0x00003C08 File Offset: 0x00001E08
	private Vector2 CalculateSeparationForce()
	{
		Vector2 vector = Vector2.zero;
		foreach (Collider2D collider2D in from x in Physics2D.OverlapCircleAll(this._pathfindOrigin.position, this._avoidanceRadius, this._avoidanceLayerMask)
			where this._entitiesToAvoid.Contains(x.Entity().id)
			select x)
		{
			if (!(collider2D.gameObject == base.gameObject))
			{
				Vector3 normalized = (this._pathfindOrigin.position - collider2D.transform.position).normalized;
				float? num = new float?(0f);
				Vector2 vector2 = normalized.Copy(null, num, null);
				float num2 = Vector2.Distance(this._pathfindOrigin.position, collider2D.transform.position);
				float num3 = this._avoidanceForce / num2;
				vector += vector2 * num3;
			}
		}
		return vector;
	}

	// Token: 0x06000068 RID: 104 RVA: 0x00003DF8 File Offset: 0x00001FF8
	[CompilerGenerated]
	private void <OnEnable>g__UpdatePath|38_0()
	{
		default(NavMeshQueryFilter).agentTypeID = 0;
		Vector3 position = this._pathfindOrigin.position;
		Vector3 vector = this._destination.value.AsVector3() + Vector3.up * this._heightOffset;
		NavMeshPath path = this._path;
		if (NavMesh.CalculatePath(position, vector, this._navMeshAreaMask.mask, this._path) && this._debugDrawPath)
		{
			for (int i = 0; i < this._path.corners.Length - 1; i++)
			{
				Debug.DrawLine(this._path.corners[i], this._path.corners[i + 1], Color.green, this._updateFrequency.value * 1.05f);
			}
		}
	}

	// Token: 0x0400005C RID: 92
	[SerializeField]
	private float _speed = 1f;

	// Token: 0x0400005D RID: 93
	[SerializeField]
	private bool _hardOrdinaryPursuit;

	// Token: 0x0400005E RID: 94
	[SerializeField]
	private float _brakeSpeed = 1f;

	// Token: 0x0400005F RID: 95
	[SerializeField]
	private float _accelerationSpeed = 5f;

	// Token: 0x04000060 RID: 96
	[SerializeField]
	private float _speedVariation = 0.03f;

	// Token: 0x04000061 RID: 97
	[SerializeField]
	private float _requiredXAmountForMovement = 0.1f;

	// Token: 0x04000062 RID: 98
	[SerializeField]
	private float _jumpCutoff = 0.8f;

	// Token: 0x04000063 RID: 99
	[SerializeField]
	private float _jumpForce = 5f;

	// Token: 0x04000064 RID: 100
	[SerializeField]
	private float _jumpCooldown = 1f;

	// Token: 0x04000065 RID: 101
	[SerializeField]
	private float _jumpDelay = 0.35f;

	// Token: 0x04000066 RID: 102
	[SerializeField]
	private FloatRef _updateFrequency;

	// Token: 0x04000067 RID: 103
	[SerializeField]
	private float _dropdownCutoff = -0.8f;

	// Token: 0x04000068 RID: 104
	[SerializeField]
	private float _knockbackMultiplier = 1f;

	// Token: 0x04000069 RID: 105
	[SerializeField]
	private float _knockbackFalloff = 5f;

	// Token: 0x0400006A RID: 106
	[SerializeField]
	private float _heightOffset = 0.5f;

	// Token: 0x0400006B RID: 107
	[SerializeField]
	private float _avoidanceRadius = 1f;

	// Token: 0x0400006C RID: 108
	[SerializeField]
	private float _avoidanceForce = 0.5f;

	// Token: 0x0400006D RID: 109
	[SerializeField]
	private LayerMask _avoidanceLayerMask;

	// Token: 0x0400006E RID: 110
	[SerializeField]
	private List<StringSO> _entitiesToAvoid;

	// Token: 0x0400006F RID: 111
	[SerializeField]
	private Event<Void> _OnBrake;

	// Token: 0x04000070 RID: 112
	[SerializeField]
	private Event<Void> _OnRunStart;

	// Token: 0x04000071 RID: 113
	[SerializeField]
	private Vector2SO _destination;

	// Token: 0x04000072 RID: 114
	[SerializeField]
	private Rigidbody2D _rigidbody;

	// Token: 0x04000073 RID: 115
	[SerializeField]
	private Transform _pathfindOrigin;

	// Token: 0x04000074 RID: 116
	[SerializeField]
	private CircleCollider2D _groundCheckCollider;

	// Token: 0x04000075 RID: 117
	[SerializeField]
	private List<BoolSO> _blockers;

	// Token: 0x04000076 RID: 118
	[SerializeField]
	private NavAreaMask _navMeshAreaMask = new NavAreaMask();

	// Token: 0x04000077 RID: 119
	private NavMeshPath _path;

	// Token: 0x04000078 RID: 120
	private Vector3 _lastValidPosition;

	// Token: 0x04000079 RID: 121
	private Vector2 _currentKnockbackVelocity;

	// Token: 0x0400007A RID: 122
	private float _speedWithVariation;

	// Token: 0x0400007B RID: 123
	private bool _runningLeft;

	// Token: 0x0400007C RID: 124
	private bool _isBraking;

	// Token: 0x0400007D RID: 125
	private bool _isRunning;

	// Token: 0x0400007E RID: 126
	[SerializeField]
	private bool _debugDrawPath;

	// Token: 0x0400007F RID: 127
	private bool _isOnJumpCooldown;
}
