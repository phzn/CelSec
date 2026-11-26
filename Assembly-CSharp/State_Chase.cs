using System;
using System.Collections.Generic;
using System.Linq;
using MEC;
using Nanachine;
using QuickLog;
using UnityEngine;
using UnityEngine.AI;
using WorkflowSO;

// Token: 0x0200005D RID: 93
public class State_Chase : State, ILoggable
{
	// Token: 0x1700006C RID: 108
	// (get) Token: 0x060002CB RID: 715 RVA: 0x0000EF23 File Offset: 0x0000D123
	// (set) Token: 0x060002CC RID: 716 RVA: 0x0000EF2B File Offset: 0x0000D12B
	public bool debugMessages { get; private set; }

	// Token: 0x060002CD RID: 717 RVA: 0x0000EF34 File Offset: 0x0000D134
	private void Awake()
	{
		if (State_Chase._layerNoPlatform == null)
		{
			State_Chase._layerNoPlatform = new int?(LayerMask.NameToLayer("Character_Ground_NoPlatform"));
		}
		if (State_Chase._layer == null)
		{
			State_Chase._layer = new int?(LayerMask.NameToLayer("Character_Ground"));
		}
	}

	// Token: 0x060002CE RID: 718 RVA: 0x0000EF84 File Offset: 0x0000D184
	public override void OnEnter()
	{
		this._path = new NavMeshPath();
		this._randomSpeedVariation = Random.Range(-this._speedVariation, this._speedVariation);
		this.UpdatePath();
		float positiveInfinity = float.PositiveInfinity;
		float value = this._updateFrequency.value;
		GameObject gameObject = base.gameObject;
		Timing.CallPeriodically(positiveInfinity, value, new Action(this.UpdatePath), gameObject, null);
	}

	// Token: 0x060002CF RID: 719 RVA: 0x0000EFE5 File Offset: 0x0000D1E5
	public override void OnExit()
	{
		this.Log("", "OnExit");
		Timing.KillCoroutines(base.gameObject);
		this._isOnJumpCooldown = false;
		this._rigidbody.gravityScale = 3f;
	}

	// Token: 0x060002D0 RID: 720 RVA: 0x0000F01A File Offset: 0x0000D21A
	private void OnDisable()
	{
		this.Log("", "OnDisable");
		this._isOnJumpCooldown = false;
		Timing.KillCoroutines(base.gameObject);
	}

	// Token: 0x060002D1 RID: 721 RVA: 0x0000F040 File Offset: 0x0000D240
	public override void OnFixedUpdate()
	{
		bool flag = this.IsGrounded();
		if (flag)
		{
			this._rigidbody.gravityScale = 0f;
		}
		else
		{
			this._rigidbody.gravityScale = 3f;
		}
		if (this._blockers.Any<BoolSO>((BoolSO x) => x.value))
		{
			this._rigidbody.velocity = this._rigidbody.velocity.Copy(new float?(0f), null);
			this.Log("Blocked by a blocker, stopping movement.", "OnFixedUpdate");
			return;
		}
		NavMeshPath path = this._path;
		if (path == null || path.corners.Length <= 1)
		{
			this.Log("No path found, stopping movement.", "OnFixedUpdate");
			this._rigidbody.velocity = this._rigidbody.velocity.Copy(new float?(0f), null);
			return;
		}
		Vector2 vector = this._pathfindOrigin.DirTo(this._path.corners[1]);
		if (flag)
		{
			bool flag2 = vector.y > this._jumpCutoff && this.DistanceTo(this._destination.value) > 0.5f;
			if (this._debugDrawPath && flag2)
			{
				Vector3 vector2 = this._path.corners[1];
				Debug.DrawLine(this._pathfindOrigin.position, vector2, flag2 ? Color.red : Color.blue, this._updateFrequency.value * 1.05f);
			}
			if (flag2 && !this._isOnJumpCooldown)
			{
				Timing.RunCoroutineSingleton(this._Jump(), base.gameObject, this.GetHashCode().ToString() + "_Jump", SingletonBehavior.Abort);
			}
			else
			{
				Timing.KillCoroutines(base.gameObject, this.GetHashCode().ToString() + "_Jump");
			}
		}
		float num = Mathf.Sign(vector.x);
		if (Mathf.Abs(vector.x) < this._requiredXToMove)
		{
			num = 0f;
		}
		float num2 = (((this._rigidbody.velocity.x > 0f && num < 0f) || (this._rigidbody.velocity.x < 0f && num > 0f)) ? this._speedDeacceleration : this._speedAcceleration);
		float num3 = num * this._speedMax + this._randomSpeedVariation;
		if (this._hardOrdinaryPursuit && DifficultyManager.IsHard)
		{
			num3 *= DifficultyManager.Tuning.chaseSpeed;
		}
		float num4 = Mathf.MoveTowards(this._rigidbody.velocity.x, num3, num2 * Time.fixedDeltaTime);
		if (Mathf.Abs(num4) > Mathf.Abs(num3))
		{
			num4 = Mathf.Sign(num4) * Mathf.Abs(num3);
		}
		Vector2 vector3 = this._rigidbody.velocity.Copy(new float?(num4), null);
		if (Mathf.Abs(vector3.x) > Mathf.Abs(num3))
		{
			vector3.x = Mathf.Sign(vector3.x) * Mathf.Abs(num3);
		}
		string text = "New velocity: ";
		Vector2 vector4 = vector3;
		this.Log(text + vector4.ToString(), "OnFixedUpdate");
		this._rigidbody.velocity = vector3;
		if (vector.y < this._dropdownCutoff)
		{
			this.Entity().gameObject.layer = State_Chase._layerNoPlatform.Value;
			return;
		}
		this.Entity().gameObject.layer = State_Chase._layer.Value;
	}

	// Token: 0x060002D2 RID: 722 RVA: 0x0000F3F1 File Offset: 0x0000D5F1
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
		}, base.gameObject, this.GetHashCode().ToString() + "_isOnJumpCooldown", SingletonBehavior.Overwrite);
		yield break;
	}

	// Token: 0x060002D3 RID: 723 RVA: 0x0000F400 File Offset: 0x0000D600
	private bool IsGrounded()
	{
		for (int i = 0; i < this._groundCheckResult.Length; i++)
		{
			this._groundCheckResult[i] = null;
		}
		CircleCollider2D circleCollider2D = this._groundCheckCollider as CircleCollider2D;
		if (circleCollider2D != null)
		{
			Vector2 vector = circleCollider2D.bounds.center;
			float radius = circleCollider2D.radius;
			Collider2D[] groundCheckResult = this._groundCheckResult;
			int layer = this.Entity().gameObject.layer;
			int? num = State_Chase._layer;
			Physics2D.OverlapCircleNonAlloc(vector, radius, groundCheckResult, ((layer == num.GetValueOrDefault()) & (num != null)) ? this._groundCheckMask : this._groundCheckMaskDroppingDown);
			bool flag = false;
			foreach (Collider2D collider2D in this._groundCheckResult.Where<Collider2D>((Collider2D x) => x != null))
			{
				if (Physics2D.Distance(circleCollider2D, collider2D).normal.y < 0f)
				{
					flag = true;
					break;
				}
			}
			this.Log(flag.ToString(), "IsGrounded");
			return flag;
		}
		CapsuleCollider2D capsuleCollider2D = this._groundCheckCollider as CapsuleCollider2D;
		if (capsuleCollider2D != null)
		{
			Vector2 vector2 = capsuleCollider2D.bounds.center;
			Vector2 size = capsuleCollider2D.size;
			CapsuleDirection2D direction = capsuleCollider2D.direction;
			float z = capsuleCollider2D.transform.eulerAngles.z;
			Collider2D[] groundCheckResult2 = this._groundCheckResult;
			int layer2 = this.Entity().gameObject.layer;
			int? num = State_Chase._layer;
			Physics2D.OverlapCapsuleNonAlloc(vector2, size, direction, z, groundCheckResult2, ((layer2 == num.GetValueOrDefault()) & (num != null)) ? this._groundCheckMask : this._groundCheckMaskDroppingDown);
			bool flag2 = false;
			foreach (Collider2D collider2D2 in this._groundCheckResult.Where<Collider2D>((Collider2D x) => x != null))
			{
				ColliderDistance2D colliderDistance2D = Physics2D.Distance(capsuleCollider2D, collider2D2);
				this.Log("Dist normal: " + colliderDistance2D.normal.ToString(), "IsGrounded");
				if (colliderDistance2D.normal.y < 0f)
				{
					flag2 = true;
					break;
				}
			}
			this.Log(flag2.ToString(), "IsGrounded");
			return flag2;
		}
		throw new Exception("Ground check collider is not a circle or capsule");
	}

	// Token: 0x060002D4 RID: 724 RVA: 0x0000F698 File Offset: 0x0000D898
	private void UpdatePath()
	{
		if (this._blockers.Any<BoolSO>((BoolSO x) => x.value))
		{
			this._path.ClearCorners();
			return;
		}
		Vector3 vector = this._destination.value.AsVector3() + Vector3.up * this._heightOffset;
		if (NavMesh.CalculatePath(this._pathfindOrigin.position, vector, this._navMeshAreaMask.mask, this._path) && this._debugDrawPath)
		{
			for (int i = 0; i < this._path.corners.Length - 1; i++)
			{
				Debug.DrawLine(this._path.corners[i], this._path.corners[i + 1], Color.green, this._updateFrequency.value * 1.05f);
			}
		}
	}

	// Token: 0x04000276 RID: 630
	[Header("Movement")]
	[SerializeField]
	private float _speedMax = 1f;

	// Token: 0x04000277 RID: 631
	[SerializeField]
	private bool _hardOrdinaryPursuit;

	// Token: 0x04000278 RID: 632
	[SerializeField]
	private float _speedAcceleration = 1f;

	// Token: 0x04000279 RID: 633
	[SerializeField]
	private float _speedDeacceleration = 5f;

	// Token: 0x0400027A RID: 634
	[SerializeField]
	private float _speedVariation = 0.03f;

	// Token: 0x0400027B RID: 635
	[SerializeField]
	private float _dropdownCutoff = -0.8f;

	// Token: 0x0400027C RID: 636
	[Header("Jumping")]
	[SerializeField]
	private float _jumpCutoff = 0.8f;

	// Token: 0x0400027D RID: 637
	[SerializeField]
	private float _jumpForce = 5f;

	// Token: 0x0400027E RID: 638
	[SerializeField]
	private float _jumpCooldown = 1f;

	// Token: 0x0400027F RID: 639
	[SerializeField]
	private float _jumpDelay = 0.35f;

	// Token: 0x04000280 RID: 640
	[Header("Pathfinding")]
	[SerializeField]
	private float _heightOffset = 0.5f;

	// Token: 0x04000281 RID: 641
	[SerializeField]
	private float _requiredXToMove = 0.1f;

	// Token: 0x04000282 RID: 642
	[SerializeField]
	private FloatRef _updateFrequency;

	// Token: 0x04000283 RID: 643
	[SerializeField]
	private NavAreaMask _navMeshAreaMask = new NavAreaMask();

	// Token: 0x04000284 RID: 644
	[SerializeField]
	private LayerMask _groundCheckMask;

	// Token: 0x04000285 RID: 645
	[SerializeField]
	private LayerMask _groundCheckMaskDroppingDown;

	// Token: 0x04000286 RID: 646
	[SerializeField]
	private Vector2SO _destination;

	// Token: 0x04000287 RID: 647
	[SerializeField]
	private Transform _pathfindOrigin;

	// Token: 0x04000288 RID: 648
	[SerializeField]
	private Rigidbody2D _rigidbody;

	// Token: 0x04000289 RID: 649
	[SerializeField]
	private Collider2D _groundCheckCollider;

	// Token: 0x0400028A RID: 650
	[SerializeField]
	private List<BoolSO> _blockers;

	// Token: 0x0400028B RID: 651
	[Space]
	[SerializeField]
	private bool _debugDrawPath;

	// Token: 0x0400028C RID: 652
	private bool _isOnJumpCooldown;

	// Token: 0x0400028D RID: 653
	private float _randomSpeedVariation;

	// Token: 0x0400028E RID: 654
	private NavMeshPath _path;

	// Token: 0x0400028F RID: 655
	private static int? _layerNoPlatform;

	// Token: 0x04000290 RID: 656
	private static int? _layer;

	// Token: 0x04000291 RID: 657
	private Collider2D[] _groundCheckResult = new Collider2D[8];
}
