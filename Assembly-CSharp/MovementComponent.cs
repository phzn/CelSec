using System;
using System.Collections.Generic;
using System.Linq;
using MEC;
using QuickLog;
using TMPro;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200003E RID: 62
[DefaultExecutionOrder(0)]
public class MovementComponent : MonoBehaviour, ILoggable, IForce
{
	// Token: 0x17000044 RID: 68
	// (get) Token: 0x060001D0 RID: 464 RVA: 0x000090CC File Offset: 0x000072CC
	// (set) Token: 0x060001D1 RID: 465 RVA: 0x000090D4 File Offset: 0x000072D4
	public bool debugMessages { get; private set; }

	// Token: 0x17000045 RID: 69
	// (get) Token: 0x060001D2 RID: 466 RVA: 0x000090DD File Offset: 0x000072DD
	// (set) Token: 0x060001D3 RID: 467 RVA: 0x000090E5 File Offset: 0x000072E5
	public Vector2 velocity { get; private set; }

	// Token: 0x060001D4 RID: 468 RVA: 0x000090EE File Offset: 0x000072EE
	private void OnEnable()
	{
		this._forceHandler.RegisterForce(this);
	}

	// Token: 0x060001D5 RID: 469 RVA: 0x000090FC File Offset: 0x000072FC
	private void OnDisable()
	{
		this._forceHandler.UnregisterForce(this);
	}

	// Token: 0x060001D6 RID: 470 RVA: 0x0000910C File Offset: 0x0000730C
	private void Awake()
	{
		this._currentLayerMask = LayerMask.GetMask(new string[] { "Collision" }) | LayerMask.GetMask(new string[] { "Platform" });
		this._entity = this.Entity();
		this._wasGrounded = this.IsGrounded();
	}

	// Token: 0x060001D7 RID: 471 RVA: 0x00009160 File Offset: 0x00007360
	private void Update()
	{
		if (this._stoppers.Any<BoolSO>((BoolSO x) => x.value))
		{
			this.velocity = Vector2.zero;
			this.Log("Movement stopped", "Update");
			return;
		}
		if (this._input.movement.y < -0.9f)
		{
			Timing.DoDelayDo(this._dropdownDuration, delegate
			{
				this.Entity().gameObject.layer = LayerMask.NameToLayer("Player_NoPlatform");
				this._currentLayerMask = LayerMask.GetMask(new string[] { "Collision" });
			}, delegate
			{
				this.Entity().gameObject.layer = LayerMask.NameToLayer("Player");
				this._currentLayerMask = LayerMask.GetMask(new string[] { "Collision" }) | LayerMask.GetMask(new string[] { "Platform" });
			}, base.gameObject, this.GetHashCode().ToString() + "PlatformDown", SingletonBehavior.Overwrite);
		}
		Vector2SO playerGroundedPositionSO = this._playerGroundedPositionSO;
		Vector2 value = this._playerGroundedPositionSO.value;
		float? num = new float?(this.Entity().position.x);
		float? num2 = null;
		playerGroundedPositionSO.value = value.Copy(num, num2);
		bool flag = this.IsGrounded();
		this._isGrounded.value = flag;
		if (flag)
		{
			this._playerGroundedPositionSO.value = this.Entity().position;
			this._airJumpsRemaining = 1;
		}
		if (!this._blockers.Any<BoolSO>((BoolSO x) => x.value))
		{
			if (this._input.jump)
			{
				bool flag2 = false;
				if (flag)
				{
					flag2 = true;
				}
				if (this._coyoteTimeTimer > 0f)
				{
					flag2 = true;
				}
				if (!flag && this._airJumpsRemaining > 0)
				{
					flag2 = true;
				}
				if (flag2)
				{
					float num3 = this._jumpHeight.finalValue;
					if (!flag && this._coyoteTimeTimer <= 0f)
					{
						this._airJumpsRemaining = 0;
						num3 *= this._airJumpMultiplier;
					}
					this.Log("Jump!", "Update");
					Vector2 velocity = this.velocity;
					num2 = new float?(num3);
					this.velocity = velocity.Copy(null, num2);
					Timing.DoDelayDo(0.1f, delegate
					{
						this._groundChecksDisabled = true;
					}, delegate
					{
						this._groundChecksDisabled = false;
					}, base.gameObject, this.GetHashCode().ToString(), SingletonBehavior.Overwrite);
					if (!flag && this._coyoteTimeTimer <= 0f)
					{
						Event<Void> onAirJump = this._onAirJump;
						if (onAirJump != null)
						{
							onAirJump.Invoke();
						}
					}
					else
					{
						Event<Void> onJump = this._onJump;
						if (onJump != null)
						{
							onJump.Invoke();
						}
					}
					this._earlyJumpRelease = false;
					this._coyoteTimeTimer = 0f;
				}
				else
				{
					this._earlyJumpTimer = this._earlyJumpTolerance;
					this.Log("Jump input buffered", "Update");
				}
			}
			bool flag3 = this.velocity.y > 0f;
			if (this._input.jumpReleased && flag3 && !this._earlyJumpRelease)
			{
				this.Log("Jump released early", "Update");
				this._earlyJumpRelease = true;
			}
			if (this._earlyJumpTimer > 0f)
			{
				this._earlyJumpTimer -= Time.deltaTime;
				if (flag)
				{
					this.Log("Buffered jump executed!", "Update");
					Vector2 velocity2 = this.velocity;
					num2 = new float?(this._jumpHeight.finalValue);
					this.velocity = velocity2.Copy(null, num2);
					Timing.DoDelayDo(0.1f, delegate
					{
						this._groundChecksDisabled = true;
					}, delegate
					{
						this._groundChecksDisabled = false;
					}, base.gameObject, this.GetHashCode().ToString(), SingletonBehavior.Overwrite);
					Event<Void> onJump2 = this._onJump;
					if (onJump2 != null)
					{
						onJump2.Invoke();
					}
					this._earlyJumpRelease = false;
					this._earlyJumpTimer = 0f;
				}
			}
			if (this._previousYVelocity > 0f && this.velocity.y <= 0f && !this._earlyJumpRelease && !flag && this._airborneTime > this._minAirborneTime)
			{
				this.Log("Jump apex reached, applying reduced gravity", "Update");
				this._apexTimer = this._apexDuration;
				Vector2 velocity3 = this.velocity;
				num2 = new float?(0f);
				this.velocity = velocity3.Copy(null, num2);
			}
			if (!flag)
			{
				this._coyoteTimeTimer -= Time.deltaTime;
			}
			else
			{
				this._coyoteTimeTimer = this._coyoteTime;
			}
		}
		if (flag)
		{
			if (!this._wasGrounded && this._airborneTime >= this._minAirborneTime)
			{
				Event<Void> onLand = this._onLand;
				if (onLand != null)
				{
					onLand.Invoke();
				}
				this._justLanded = true;
				this.Log("Landed!", "Update");
			}
			this._airborneTime = 0f;
		}
		else
		{
			this._airborneTime += Time.deltaTime;
		}
		this._isFalling.value = !flag && this.velocity.y < 0f && this._airborneTime >= this._minAirborneTime;
		this._wasGrounded = flag;
		this._previousYVelocity = this.velocity.y;
	}

	// Token: 0x060001D8 RID: 472 RVA: 0x00009648 File Offset: 0x00007848
	private void FixedUpdate()
	{
		bool flag = this._blockers.Any<BoolSO>((BoolSO x) => x.value);
		float finalValue = this._maxSpeed.finalValue;
		Vector2 vector = base.gameObject.To(this._input.aimPosition);
		if (this._input.movement.x <= 0f || vector.x <= 0f)
		{
			if (this._input.movement.x < 0f)
			{
				bool flag2 = vector.x < 0f;
			}
		}
		float num = this._input.movement.x;
		if (this._isSprinting.value)
		{
			if (this._input.movement.x < 0f)
			{
				num = -1f;
			}
			else if (this._input.movement.x > 0f)
			{
				num = 1f;
			}
		}
		if (this.IsBlockedHorizontally())
		{
			this.Log("Is blocked horizontally, removing X-input", "FixedUpdate");
			num = 0f;
			Vector2 velocity = this.velocity;
			float? num2 = new float?(0f);
			float? num3 = null;
			this.velocity = velocity.Copy(num2, num3);
		}
		this._isWalking.value = Mathf.Abs(num) > 0.01f;
		bool flag3 = this.IsGrounded();
		this._isGrounded.value = flag3;
		if (flag3)
		{
			if (this._justLanded)
			{
				this._justLanded = false;
				if (this.velocity.y <= 0f)
				{
					float x2 = this.velocity.x;
					Vector3 vector2 = Vector3.ProjectOnPlane(this.velocity, this._groundNormal);
					float? num4 = new float?(x2);
					float? num3 = null;
					float? num5 = num3;
					num3 = null;
					this.velocity = vector2.Copy(num4, num5, num3);
				}
			}
			if (!this._justLanded)
			{
				Vector2 vector3 = -Vector2.Perpendicular(this._groundNormal).normalized;
				object obj = (flag ? 0f : (num * finalValue));
				float num6 = Vector2.Dot(this.velocity, vector3);
				object obj2 = obj;
				float num7 = obj2 - num6;
				float num8 = ((Mathf.Abs(obj2) > 0.01f) ? this._acceleration : this._groundDeceleration);
				float num9 = Mathf.Pow(Mathf.Abs(num7) * num8, this._movePower) * Mathf.Sign(num7) * Time.fixedDeltaTime;
				this.velocity += vector3 * num9;
				if (this.debugMessages)
				{
					Debug.DrawRay(this.Entity().position, vector3 * num9, Color.yellow);
				}
			}
			float num10 = Vector2.Dot(this.velocity, this._groundNormal);
			if (num10 < 0f)
			{
				this.velocity -= this._groundNormal * num10;
			}
			if (this._onlyOneRayHit && (this.velocity.y <= 0f || Mathf.Abs(this._input.movement.x) <= 0.1f))
			{
				Vector2 velocity2 = this.velocity;
				float? num3 = new float?(this.velocity.y - 0.5f);
				this.velocity = velocity2.Copy(null, num3);
			}
		}
		else
		{
			float num11 = (flag ? 0f : (num * finalValue));
			float num12 = num11 - this.velocity.x;
			float airDeceleration = this._airDeceleration;
			float num13 = ((Mathf.Abs(num11) > 0.01f) ? this._acceleration : airDeceleration);
			float num14 = Mathf.Pow(Mathf.Abs(num12) * num13, this._movePower) * Mathf.Sign(num12) * Time.fixedDeltaTime;
			Vector2 velocity3 = this.velocity;
			float? num15 = new float?(this.velocity.x + num14);
			float? num3 = null;
			this.velocity = velocity3.Copy(num15, num3);
			if (this._apexTimer > 0f)
			{
				Vector2 velocity4 = this.velocity;
				Vector2 velocity5 = this.velocity;
				num3 = new float?(-this._maxFallSpeed);
				this.velocity = Vector2.MoveTowards(velocity4, velocity5.Copy(null, num3), Time.fixedDeltaTime * this._gravity * this._apexGravityMultiplier);
				this._apexTimer -= Time.fixedDeltaTime;
			}
			else if (this._earlyJumpRelease && this.velocity.y > 0f)
			{
				Vector2 velocity6 = this.velocity;
				Vector2 velocity7 = this.velocity;
				num3 = new float?(-this._maxFallSpeed);
				this.velocity = Vector2.MoveTowards(velocity6, velocity7.Copy(null, num3), Time.fixedDeltaTime * this._gravity * this._extraGravityMultiplier);
			}
			else
			{
				Vector2 velocity8 = this.velocity;
				Vector2 velocity9 = this.velocity;
				num3 = new float?(-this._maxFallSpeed);
				this.velocity = Vector2.MoveTowards(velocity8, velocity9.Copy(null, num3), Time.fixedDeltaTime * this._gravity);
			}
			if (this.velocity.y < -this._maxFallSpeed)
			{
				Vector2 velocity10 = this.velocity;
				num3 = new float?(-this._maxFallSpeed);
				this.velocity = velocity10.Copy(null, num3);
			}
		}
		if (this.debugMessages)
		{
			Debug.DrawRay(this.Entity().position + Vector3.up, this.velocity, Color.cyan);
		}
	}

	// Token: 0x060001D9 RID: 473 RVA: 0x00009BCE File Offset: 0x00007DCE
	private void LateUpdate()
	{
		this._debugUITextVelocity.text = string.Format("Velocity: {0}", this.velocity);
	}

	// Token: 0x060001DA RID: 474 RVA: 0x00009BF0 File Offset: 0x00007DF0
	private bool IsGrounded()
	{
		if (this._groundChecksDisabled)
		{
			return false;
		}
		float outerRaycastsLength = this._outerRaycastsLength;
		float outerRaycastsLength2 = this._outerRaycastsLength;
		Vector2 vector = this._playerCapsuleCollider.bounds.extents;
		Vector3 vector2 = this._entity.transform.position + new Vector3(0f, 0.005f);
		Vector3 vector3 = this._entity.transform.position + new Vector3(-vector.x + this._outerRaycastsWidth, this._outerRaycastsHeight);
		Vector3 vector4 = this._entity.transform.position + new Vector3(vector.x - this._outerRaycastsWidth, this._outerRaycastsHeight);
		RaycastHit2D raycastHit2D = Physics2D.Raycast(vector2, Vector2.down, outerRaycastsLength, this._currentLayerMask);
		RaycastHit2D raycastHit2D2 = Physics2D.Raycast(vector3, Vector2.down, outerRaycastsLength2, this._currentLayerMask);
		RaycastHit2D raycastHit2D3 = Physics2D.Raycast(vector4, Vector2.down, outerRaycastsLength2, this._currentLayerMask);
		this._onlyOneRayHit = (raycastHit2D.collider != null && raycastHit2D2.collider == null && raycastHit2D3.collider == null) || (raycastHit2D2.collider != null && raycastHit2D.collider == null && raycastHit2D3.collider == null) || (raycastHit2D3.collider != null && raycastHit2D.collider == null && raycastHit2D2.collider == null);
		if (this.debugMessages)
		{
			Debug.DrawRay(vector2, Vector2.down * outerRaycastsLength, (raycastHit2D.collider != null) ? Color.red : Color.green);
			Debug.DrawRay(vector3, Vector2.down * outerRaycastsLength2, (raycastHit2D2.collider != null) ? Color.red : Color.green);
			Debug.DrawRay(vector4, Vector2.down * outerRaycastsLength2, (raycastHit2D3.collider != null) ? Color.red : Color.green);
		}
		if (raycastHit2D.collider != null || raycastHit2D2.collider != null || raycastHit2D3.collider != null)
		{
			RaycastHit2D raycastHit2D4 = ((raycastHit2D.collider != null) ? raycastHit2D : ((raycastHit2D2.collider != null) ? raycastHit2D2 : raycastHit2D3));
			this._groundNormal = raycastHit2D4.normal;
			if (this.debugMessages)
			{
				Debug.DrawRay(this.Entity().position, this._groundNormal, Color.magenta);
			}
			if (Vector2.Angle(raycastHit2D4.normal, Vector2.up) <= this._maxSlopeAngle)
			{
				return true;
			}
		}
		this._groundNormal = Vector2.up;
		if (this.debugMessages)
		{
			Debug.DrawRay(vector2, Vector2.down * outerRaycastsLength, (raycastHit2D.collider != null) ? Color.red : Color.green);
			Debug.DrawRay(vector3, Vector2.down * outerRaycastsLength2, (raycastHit2D2.collider != null) ? Color.red : Color.green);
			Debug.DrawRay(vector4, Vector2.down * outerRaycastsLength2, (raycastHit2D3.collider != null) ? Color.red : Color.green);
		}
		return false;
	}

	// Token: 0x060001DB RID: 475 RVA: 0x00009F84 File Offset: 0x00008184
	private bool IsBlockedHorizontally()
	{
		if (Mathf.Abs(this._input.movement.x) < 0.05f)
		{
			return false;
		}
		Vector2 vector = new Vector2(Mathf.Sign(this._input.movement.x), 0f);
		float num = 0.07f;
		Vector2 vector2 = this._playerCapsuleCollider.bounds.center;
		Vector2 vector3 = this._playerCapsuleCollider.bounds.size * 0.95f;
		vector3.y -= 0.4f;
		RaycastHit2D raycastHit2D = Physics2D.BoxCast(vector2, vector3, 0f, vector, num, LayerMask.GetMask(new string[] { "Collision" }));
		bool flag = raycastHit2D.collider != null && Vector2.Angle(raycastHit2D.normal, Vector2.up) > this._maxSlopeAngle;
		if (this.debugMessages)
		{
			Color color = (flag ? Color.red : Color.green);
			Debug.DrawLine(vector2 - vector3 / 2f, vector2 + new Vector2(vector3.x / 2f, -vector3.y / 2f), color);
			Debug.DrawLine(vector2 - vector3 / 2f, vector2 + new Vector2(-vector3.x / 2f, vector3.y / 2f), color);
			Debug.DrawLine(vector2 + vector3 / 2f, vector2 + new Vector2(vector3.x / 2f, vector3.y / 2f), color);
			Debug.DrawLine(vector2 + new Vector2(-vector3.x / 2f, vector3.y / 2f), vector2 + new Vector2(vector3.x / 2f, vector3.y / 2f), color);
			Debug.DrawRay(vector2, vector * num, color);
		}
		return flag;
	}

	// Token: 0x040001AC RID: 428
	[Header("Movement")]
	[SerializeField]
	private Attribute _maxSpeed;

	// Token: 0x040001AD RID: 429
	[SerializeField]
	private float _acceleration = 20f;

	// Token: 0x040001AE RID: 430
	[SerializeField]
	private float _groundDeceleration = 10f;

	// Token: 0x040001AF RID: 431
	[SerializeField]
	private float _airDeceleration = 10f;

	// Token: 0x040001B0 RID: 432
	[SerializeField]
	private float _movePower = 1f;

	// Token: 0x040001B1 RID: 433
	[Header("Jumping")]
	[SerializeField]
	private Attribute _jumpHeight;

	// Token: 0x040001B2 RID: 434
	[SerializeField]
	private float _gravity = 15f;

	// Token: 0x040001B3 RID: 435
	[SerializeField]
	private float _maxFallSpeed = 8f;

	// Token: 0x040001B4 RID: 436
	[SerializeField]
	private float _extraGravityMultiplier = 3f;

	// Token: 0x040001B5 RID: 437
	[SerializeField]
	private float _earlyJumpTolerance = 0.2f;

	// Token: 0x040001B6 RID: 438
	[SerializeField]
	private float _apexGravityMultiplier;

	// Token: 0x040001B7 RID: 439
	[SerializeField]
	private float _apexDuration = 0.075f;

	// Token: 0x040001B8 RID: 440
	[SerializeField]
	private float _coyoteTime = 0.075f;

	// Token: 0x040001B9 RID: 441
	[SerializeField]
	private float _maxSlopeAngle = 30f;

	// Token: 0x040001BA RID: 442
	[SerializeField]
	private float _dropdownDuration = 0.1f;

	// Token: 0x040001BB RID: 443
	[SerializeField]
	private float _minAirborneTime = 0.1f;

	// Token: 0x040001BC RID: 444
	[SerializeField]
	private float _airJumpMultiplier = 0.4f;

	// Token: 0x040001BD RID: 445
	[Header("Ground checking")]
	[SerializeField]
	private float _outerRaycastsHeight = 0.1f;

	// Token: 0x040001BE RID: 446
	[SerializeField]
	private float _outerRaycastsWidth = 0.1f;

	// Token: 0x040001BF RID: 447
	[SerializeField]
	private float _outerRaycastsLength = 0.017f;

	// Token: 0x040001C0 RID: 448
	[Space]
	[SerializeField]
	private List<BoolSO> _stoppers;

	// Token: 0x040001C1 RID: 449
	[SerializeField]
	private List<BoolSO> _blockers;

	// Token: 0x040001C2 RID: 450
	[Space]
	[SerializeField]
	private InputSO _input;

	// Token: 0x040001C3 RID: 451
	[SerializeField]
	private BoolGO _isFalling;

	// Token: 0x040001C4 RID: 452
	[SerializeField]
	private BoolRef _isSprinting;

	// Token: 0x040001C5 RID: 453
	[SerializeField]
	private Event<Void> _onJump;

	// Token: 0x040001C6 RID: 454
	[SerializeField]
	private Event<Void> _onAirJump;

	// Token: 0x040001C7 RID: 455
	[SerializeField]
	private Event<Void> _onLand;

	// Token: 0x040001C8 RID: 456
	[SerializeField]
	private ForceHandler _forceHandler;

	// Token: 0x040001C9 RID: 457
	[SerializeField]
	private CapsuleCollider2D _playerCapsuleCollider;

	// Token: 0x040001CA RID: 458
	[SerializeField]
	private TextMeshProUGUI _debugUITextVelocity;

	// Token: 0x040001CB RID: 459
	[SerializeField]
	private Vector2SO _playerGroundedPositionSO;

	// Token: 0x040001CC RID: 460
	[SerializeField]
	private BoolRef _isWalking;

	// Token: 0x040001CD RID: 461
	[SerializeField]
	private BoolRef _isGrounded;

	// Token: 0x040001D0 RID: 464
	private bool _earlyJumpRelease;

	// Token: 0x040001D1 RID: 465
	private float _earlyJumpTimer;

	// Token: 0x040001D2 RID: 466
	private float _apexTimer;

	// Token: 0x040001D3 RID: 467
	private float _previousYVelocity;

	// Token: 0x040001D4 RID: 468
	private float _coyoteTimeTimer;

	// Token: 0x040001D5 RID: 469
	private bool _groundChecksDisabled;

	// Token: 0x040001D6 RID: 470
	private bool _wasGrounded;

	// Token: 0x040001D7 RID: 471
	private Entity _entity;

	// Token: 0x040001D8 RID: 472
	private Vector2 _groundNormal = Vector2.up;

	// Token: 0x040001D9 RID: 473
	private int _currentLayerMask;

	// Token: 0x040001DA RID: 474
	private float _airborneTime;

	// Token: 0x040001DB RID: 475
	private int _airJumpsRemaining;

	// Token: 0x040001DC RID: 476
	private bool _justLanded;

	// Token: 0x040001DD RID: 477
	private bool _onlyOneRayHit;
}
