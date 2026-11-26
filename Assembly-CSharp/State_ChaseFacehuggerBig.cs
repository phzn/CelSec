using System;
using System.Collections.Generic;
using System.Linq;
using MEC;
using Nanachine;
using QuickLog;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using WorkflowSO;

// Token: 0x0200005E RID: 94
public class State_ChaseFacehuggerBig : State, ILoggable
{
	// Token: 0x1700006D RID: 109
	// (get) Token: 0x060002D8 RID: 728 RVA: 0x0000F83D File Offset: 0x0000DA3D
	// (set) Token: 0x060002D9 RID: 729 RVA: 0x0000F845 File Offset: 0x0000DA45
	public bool debugMessages { get; private set; }

	// Token: 0x060002DA RID: 730 RVA: 0x0000F850 File Offset: 0x0000DA50
	private void Awake()
	{
		if (State_ChaseFacehuggerBig._layerNoPlatform == null)
		{
			State_ChaseFacehuggerBig._layerNoPlatform = new int?(LayerMask.NameToLayer("Character_Ground_NoPlatform"));
		}
		if (State_ChaseFacehuggerBig._layer == null)
		{
			State_ChaseFacehuggerBig._layer = new int?(LayerMask.NameToLayer("Character_Ground"));
		}
	}

	// Token: 0x060002DB RID: 731 RVA: 0x0000F8A0 File Offset: 0x0000DAA0
	public override void OnEnter()
	{
		this._path = new NavMeshPath();
		this._isOnJumpCooldown = false;
		this._lockedDirectionX = 0f;
		this._currentAnimStateName = "";
		Timing.RunCoroutineSingleton(this._BehaviorLoop(), base.gameObject, this.GetHashCode().ToString() + "Loop", SingletonBehavior.Abort);
	}

	// Token: 0x060002DC RID: 732 RVA: 0x0000F900 File Offset: 0x0000DB00
	public override void OnExit()
	{
		this.Log("", "OnExit");
		Timing.KillCoroutines(base.gameObject);
		this._rigidbody.gravityScale = 3f;
		this._rigidbody.velocity = new Vector2(0f, this._rigidbody.velocity.y);
	}

	// Token: 0x060002DD RID: 733 RVA: 0x0000F95E File Offset: 0x0000DB5E
	private void OnDisable()
	{
		this.Log("", "OnDisable");
		Timing.KillCoroutines(base.gameObject);
	}

	// Token: 0x060002DE RID: 734 RVA: 0x0000F97C File Offset: 0x0000DB7C
	private IEnumerator<float> _BehaviorLoop()
	{
		this._currentState = State_ChaseFacehuggerBig.BehaviorState.WaitingToStart;
		this.UpdatePath();
		float num = 0f;
		if (this._path != null && this._path.corners.Length > 1)
		{
			num = Mathf.Sign(this._pathfindOrigin.DirTo(this._path.corners[1]).x);
		}
		else if (this._destination != null)
		{
			num = Mathf.Sign(this._destination.value.x - this._pathfindOrigin.position.x);
		}
		this._lockedDirectionX = num;
		this.PlayAnimation(this._animStart);
		if (this._startDelay > 0f)
		{
			yield return Timing.WaitForSeconds(this._startDelay);
		}
		else
		{
			yield return Timing.WaitForSeconds(0.1f);
		}
		this._currentState = State_ChaseFacehuggerBig.BehaviorState.Stopping;
		this.PlayAnimation(this._animStop);
		yield return Timing.WaitForSeconds(Mathf.Max(this._stopDuration, 0.1f));
		while (base.gameObject.activeInHierarchy)
		{
			this.UpdatePath();
			float num2;
			if (this._path != null && this._path.corners.Length > 1)
			{
				num2 = Mathf.Sign(this._pathfindOrigin.DirTo(this._path.corners[1]).x);
			}
			else
			{
				num2 = Mathf.Sign(this._destination.value.x - this._pathfindOrigin.position.x);
			}
			this._lockedDirectionX = num2;
			this._currentState = State_ChaseFacehuggerBig.BehaviorState.Charging;
			if (this._onStartCharge != null)
			{
				this._onStartCharge.Invoke(base.gameObject);
			}
			this.PlayAnimation(this._animCharge);
			yield return Timing.WaitForSeconds(Mathf.Max(this._chargeDuration, 0.1f));
			this._currentState = State_ChaseFacehuggerBig.BehaviorState.Stopping;
			this.PlayAnimation(this._animStop);
			yield return Timing.WaitForSeconds(Mathf.Max(this._stopDuration, 0.1f));
		}
		yield break;
	}

	// Token: 0x060002DF RID: 735 RVA: 0x0000F98C File Offset: 0x0000DB8C
	public override void OnFixedUpdate()
	{
		if (this._blockers.Any<BoolSO>((BoolSO x) => x.value))
		{
			this._rigidbody.velocity = new Vector2(0f, this._rigidbody.velocity.y);
			if (this._currentAnimStateName != this._animStop)
			{
				this.PlayAnimation(this._animStop);
			}
			return;
		}
		bool flag = this.IsGrounded();
		this._rigidbody.gravityScale = (float)(flag ? 0 : 3);
		if (flag && this._canJump && !this._isOnJumpCooldown && this._currentState == State_ChaseFacehuggerBig.BehaviorState.Charging && this._path != null && this._path.corners.Length > 1 && this._pathfindOrigin.DirTo(this._path.corners[1]).y > this._jumpCutoff)
		{
			Timing.RunCoroutineSingleton(this._Jump(), base.gameObject, this.GetHashCode().ToString() + "_Jump", SingletonBehavior.Abort);
		}
		float num = 0f;
		float num2 = this._deacceleration;
		switch (this._currentState)
		{
		case State_ChaseFacehuggerBig.BehaviorState.Charging:
			num = this._lockedDirectionX * this._speedCharge;
			num2 = ((Mathf.Abs(num) > Mathf.Abs(this._rigidbody.velocity.x)) ? this._acceleration : this._deacceleration);
			break;
		case State_ChaseFacehuggerBig.BehaviorState.Stopping:
			num = this._lockedDirectionX * this._speedDuringStop;
			num2 = this._deacceleration;
			break;
		case State_ChaseFacehuggerBig.BehaviorState.WaitingToStart:
			num = this._lockedDirectionX * this._speedStart;
			num2 = ((Mathf.Abs(num) > Mathf.Abs(this._rigidbody.velocity.x)) ? this._acceleration : this._deacceleration);
			break;
		}
		float num3 = (num - this._rigidbody.velocity.x) * num2 * Time.fixedDeltaTime;
		this._rigidbody.velocity = new Vector2(this._rigidbody.velocity.x + num3, this._rigidbody.velocity.y);
		if (this._currentState == State_ChaseFacehuggerBig.BehaviorState.Stopping && Mathf.Abs(num) < 0.01f && Mathf.Abs(this._rigidbody.velocity.x) < this._hardStopThreshold)
		{
			this._rigidbody.velocity = new Vector2(0f, this._rigidbody.velocity.y);
		}
		if (this._debugDrawPath)
		{
			Color color = Color.white;
			if (this._currentState == State_ChaseFacehuggerBig.BehaviorState.Charging)
			{
				color = Color.green;
			}
			else if (this._currentState == State_ChaseFacehuggerBig.BehaviorState.Stopping)
			{
				color = Color.red;
			}
			else if (this._currentState == State_ChaseFacehuggerBig.BehaviorState.WaitingToStart)
			{
				color = Color.blue;
			}
			Debug.DrawRay(base.transform.position, Vector3.right * num, color);
		}
	}

	// Token: 0x060002E0 RID: 736 RVA: 0x0000FC6D File Offset: 0x0000DE6D
	private void PlayAnimation(string animName)
	{
		if (!this._animator)
		{
			return;
		}
		if (string.IsNullOrEmpty(animName))
		{
			return;
		}
		if (this._currentAnimStateName == animName)
		{
			return;
		}
		this._currentAnimStateName = animName;
		this._animator.CrossFadeInFixedTime(animName, 0.1f);
	}

	// Token: 0x060002E1 RID: 737 RVA: 0x0000FCAD File Offset: 0x0000DEAD
	private IEnumerator<float> _Jump()
	{
		this._isOnJumpCooldown = true;
		yield return Timing.WaitForSeconds(this._jumpDelay);
		this._rigidbody.AddForce(Vector2.up * this._jumpForce, ForceMode2D.Impulse);
		yield return Timing.WaitForSeconds(this._jumpCooldown);
		this._isOnJumpCooldown = false;
		yield break;
	}

	// Token: 0x060002E2 RID: 738 RVA: 0x0000FCBC File Offset: 0x0000DEBC
	private void UpdatePath()
	{
		if (this._destination == null || this._pathfindOrigin == null)
		{
			return;
		}
		if (this._path == null)
		{
			this._path = new NavMeshPath();
		}
		int num = -1;
		Vector3 vector = this._destination.value;
		if (NavMesh.CalculatePath(this._pathfindOrigin.position, vector, num, this._path) && this._debugDrawPath)
		{
			for (int i = 0; i < this._path.corners.Length - 1; i++)
			{
				Debug.DrawLine(this._path.corners[i], this._path.corners[i + 1], Color.yellow, 0.1f);
			}
		}
	}

	// Token: 0x060002E3 RID: 739 RVA: 0x0000FD7C File Offset: 0x0000DF7C
	private bool IsGrounded()
	{
		if (this._groundCheckCollider == null)
		{
			return false;
		}
		ContactFilter2D contactFilter2D = default(ContactFilter2D);
		contactFilter2D.useLayerMask = true;
		contactFilter2D.layerMask = this._groundCheckMask;
		return this._groundCheckCollider.OverlapCollider(contactFilter2D, this._groundCheckResult) > 0;
	}

	// Token: 0x04000293 RID: 659
	[Header("Events")]
	[SerializeField]
	private UnityEvent<GameObject> _onStartCharge;

	// Token: 0x04000294 RID: 660
	[Header("Spawn Settings")]
	[SerializeField]
	private float _startDelay = 3f;

	// Token: 0x04000295 RID: 661
	[SerializeField]
	private float _speedStart = 2f;

	// Token: 0x04000296 RID: 662
	[SerializeField]
	private string _animStart = "Roar";

	// Token: 0x04000297 RID: 663
	[Header("Charge Settings")]
	[SerializeField]
	private float _chargeDuration = 1.5f;

	// Token: 0x04000298 RID: 664
	[SerializeField]
	private float _speedCharge = 6f;

	// Token: 0x04000299 RID: 665
	[SerializeField]
	private string _animCharge = "Run";

	// Token: 0x0400029A RID: 666
	[Header("Stop Settings")]
	[SerializeField]
	private float _stopDuration = 1f;

	// Token: 0x0400029B RID: 667
	[SerializeField]
	private float _speedDuringStop;

	// Token: 0x0400029C RID: 668
	[SerializeField]
	private float _hardStopThreshold = 0.5f;

	// Token: 0x0400029D RID: 669
	[SerializeField]
	private string _animStop = "Idle";

	// Token: 0x0400029E RID: 670
	[Header("Movement Physics")]
	[SerializeField]
	private float _acceleration = 15f;

	// Token: 0x0400029F RID: 671
	[SerializeField]
	private float _deacceleration = 20f;

	// Token: 0x040002A0 RID: 672
	[Header("Jumping")]
	[SerializeField]
	private bool _canJump = true;

	// Token: 0x040002A1 RID: 673
	[SerializeField]
	private float _jumpCutoff = 0.8f;

	// Token: 0x040002A2 RID: 674
	[SerializeField]
	private float _jumpForce = 5f;

	// Token: 0x040002A3 RID: 675
	[SerializeField]
	private float _jumpCooldown = 1f;

	// Token: 0x040002A4 RID: 676
	[SerializeField]
	private float _jumpDelay = 0.35f;

	// Token: 0x040002A5 RID: 677
	[Header("Pathfinding")]
	[SerializeField]
	private NavAreaMask _navMeshAreaMask = new NavAreaMask();

	// Token: 0x040002A6 RID: 678
	[SerializeField]
	private LayerMask _groundCheckMask;

	// Token: 0x040002A7 RID: 679
	[SerializeField]
	private LayerMask _groundCheckMaskDroppingDown;

	// Token: 0x040002A8 RID: 680
	[SerializeField]
	private Vector2SO _destination;

	// Token: 0x040002A9 RID: 681
	[SerializeField]
	private Transform _pathfindOrigin;

	// Token: 0x040002AA RID: 682
	[SerializeField]
	private Rigidbody2D _rigidbody;

	// Token: 0x040002AB RID: 683
	[SerializeField]
	private Collider2D _groundCheckCollider;

	// Token: 0x040002AC RID: 684
	[SerializeField]
	private Animator _animator;

	// Token: 0x040002AD RID: 685
	[SerializeField]
	private List<BoolSO> _blockers;

	// Token: 0x040002AE RID: 686
	[Space]
	[SerializeField]
	private bool _debugDrawPath;

	// Token: 0x040002AF RID: 687
	private State_ChaseFacehuggerBig.BehaviorState _currentState;

	// Token: 0x040002B0 RID: 688
	private float _lockedDirectionX;

	// Token: 0x040002B1 RID: 689
	private bool _isOnJumpCooldown;

	// Token: 0x040002B2 RID: 690
	private string _currentAnimStateName;

	// Token: 0x040002B3 RID: 691
	private NavMeshPath _path;

	// Token: 0x040002B4 RID: 692
	private static int? _layerNoPlatform;

	// Token: 0x040002B5 RID: 693
	private static int? _layer;

	// Token: 0x040002B6 RID: 694
	private Collider2D[] _groundCheckResult = new Collider2D[8];

	// Token: 0x020001E5 RID: 485
	private enum BehaviorState
	{
		// Token: 0x04000A33 RID: 2611
		Charging,
		// Token: 0x04000A34 RID: 2612
		Stopping,
		// Token: 0x04000A35 RID: 2613
		WaitingToStart
	}
}
