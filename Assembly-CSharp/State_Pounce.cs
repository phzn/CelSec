using System;
using System.Linq;
using MEC;
using Nanachine;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000060 RID: 96
public class State_Pounce : State, ILoggable
{
	// Token: 0x1700006E RID: 110
	// (get) Token: 0x060002ED RID: 749 RVA: 0x0001002B File Offset: 0x0000E22B
	// (set) Token: 0x060002EE RID: 750 RVA: 0x00010033 File Offset: 0x0000E233
	public bool debugMessages { get; private set; }

	// Token: 0x060002EF RID: 751 RVA: 0x0001003C File Offset: 0x0000E23C
	public override void OnEnter()
	{
		this.Log("", "OnEnter");
		this._hasPounced = false;
		this._hasLanded = false;
		this._rigidbody.velocity = Vector2.zero;
		this.Entity().gameObject.layer = LayerMask.NameToLayer("Character_Flying");
		Timing.CallDelayed(this._windup, delegate
		{
			this.Log("Pouncing", "OnEnter");
			this._rigidbody.velocity = this.DirTo(this._target.value) * this._jumpStrength + Vector2.up * this._jumpHeight;
			if (this._rigidbody.velocity.y > this._jumpHeight)
			{
				Rigidbody2D rigidbody = this._rigidbody;
				Vector2 velocity = this._rigidbody.velocity;
				float? num = new float?(this._jumpHeight);
				rigidbody.velocity = velocity.Copy(null, num);
			}
			Event<Void> onPounce = this._OnPounce;
			if (onPounce != null)
			{
				onPounce.Invoke();
			}
			Timing.CallDelayed(0.15f, delegate
			{
				this.Entity().gameObject.layer = LayerMask.NameToLayer("Character_Ground");
				this.Log("Landed", "OnEnter");
				this._hasPounced = true;
				this._hasLanded = false;
			}, base.gameObject);
		}, base.gameObject);
	}

	// Token: 0x060002F0 RID: 752 RVA: 0x000100AF File Offset: 0x0000E2AF
	public override void OnExit()
	{
		Timing.KillCoroutines(base.gameObject);
	}

	// Token: 0x060002F1 RID: 753 RVA: 0x000100BD File Offset: 0x0000E2BD
	private void OnDisable()
	{
		Timing.KillCoroutines(base.gameObject);
	}

	// Token: 0x060002F2 RID: 754 RVA: 0x000100CC File Offset: 0x0000E2CC
	public override void OnFixedUpdate()
	{
		if (this._hasLanded)
		{
			this._rigidbody.velocity = Vector2.zero;
			return;
		}
		if (this.IsGrounded())
		{
			this._rigidbody.gravityScale = 0f;
		}
		else
		{
			this._rigidbody.gravityScale = 1f;
		}
		if (this._hasPounced && this.IsGrounded())
		{
			this._hasLanded = true;
			this._hasPounced = false;
			this._rigidbody.velocity = Vector2.zero;
			Event<Void> onLand = this._OnLand;
			if (onLand == null)
			{
				return;
			}
			onLand.Invoke();
		}
	}

	// Token: 0x060002F3 RID: 755 RVA: 0x0001015C File Offset: 0x0000E35C
	private bool IsGrounded()
	{
		for (int i = 0; i < this._groundCheckResult.Length; i++)
		{
			this._groundCheckResult[i] = null;
		}
		CircleCollider2D circleCollider2D = this._groundCheckCollider as CircleCollider2D;
		if (circleCollider2D != null)
		{
			Physics2D.OverlapCircleNonAlloc(circleCollider2D.bounds.center, circleCollider2D.radius, this._groundCheckResult, this._groundCheckMask);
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
			Physics2D.OverlapCapsuleNonAlloc(capsuleCollider2D.bounds.center, capsuleCollider2D.size, capsuleCollider2D.direction, capsuleCollider2D.transform.eulerAngles.z, this._groundCheckResult, this._groundCheckMask);
			bool flag2 = false;
			foreach (Collider2D collider2D2 in this._groundCheckResult.Where<Collider2D>((Collider2D x) => x != null))
			{
				if (Physics2D.Distance(capsuleCollider2D, collider2D2).normal.y < 0f)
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

	// Token: 0x040002C4 RID: 708
	[SerializeField]
	private float _windup = 1f;

	// Token: 0x040002C5 RID: 709
	[SerializeField]
	private float _jumpStrength = 5f;

	// Token: 0x040002C6 RID: 710
	[SerializeField]
	private float _jumpHeight = 1f;

	// Token: 0x040002C7 RID: 711
	[SerializeField]
	private Vector2SO _target;

	// Token: 0x040002C8 RID: 712
	[SerializeField]
	private Rigidbody2D _rigidbody;

	// Token: 0x040002C9 RID: 713
	[SerializeField]
	private LayerMask _groundCheckMask;

	// Token: 0x040002CA RID: 714
	[SerializeField]
	private Collider2D _groundCheckCollider;

	// Token: 0x040002CB RID: 715
	[SerializeField]
	private Event<Void> _OnPounce;

	// Token: 0x040002CC RID: 716
	[SerializeField]
	private Event<Void> _OnLand;

	// Token: 0x040002CD RID: 717
	private bool _hasPounced;

	// Token: 0x040002CE RID: 718
	private bool _hasLanded;

	// Token: 0x040002D0 RID: 720
	private Collider2D[] _groundCheckResult = new Collider2D[8];
}
