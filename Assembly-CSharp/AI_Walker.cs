using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using MEC;
using UnityEngine;
using UnityEngine.AI;
using WorkflowSO;

// Token: 0x02000012 RID: 18
public class AI_Walker : MonoBehaviour, IKnockbackable
{
	// Token: 0x17000006 RID: 6
	// (get) Token: 0x06000073 RID: 115 RVA: 0x0000411C File Offset: 0x0000231C
	private bool isGrounded
	{
		get
		{
			for (int i = 0; i < this._groundCheckResult.Length; i++)
			{
				this._groundCheckResult[i] = null;
			}
			Physics2D.OverlapCircleNonAlloc(this._groundCheckCollider.bounds.center, this._groundCheckCollider.radius, this._groundCheckResult, LayerMask.GetMask(new string[] { "Collision" }) | LayerMask.GetMask(new string[] { "Platform" }));
			return this._groundCheckResult.Length != 0;
		}
	}

	// Token: 0x06000074 RID: 116 RVA: 0x000041A8 File Offset: 0x000023A8
	private void Awake()
	{
		this._uuidJump = this.GetHashCode().ToString() + "_Jump";
		int num = AI_Walker._layerGround.GetValueOrDefault();
		if (AI_Walker._layerGround == null)
		{
			num = LayerMask.NameToLayer("Character_Ground");
			AI_Walker._layerGround = new int?(num);
		}
		num = AI_Walker._layerGroundNoPlatform.GetValueOrDefault();
		if (AI_Walker._layerGroundNoPlatform == null)
		{
			num = LayerMask.NameToLayer("Character_Ground_NoPlatform");
			AI_Walker._layerGroundNoPlatform = new int?(num);
		}
		this._entity = this.Entity();
	}

	// Token: 0x06000075 RID: 117 RVA: 0x0000423C File Offset: 0x0000243C
	private void OnEnable()
	{
		this._path = new NavMeshPath();
		this._speedWithVariation = this._speed + Random.Range(-this._speedVariation, this._speedVariation);
		Timing.CallPeriodically(float.PositiveInfinity, this._updateFrequency.value, new Action(this.<OnEnable>g__UpdatePath|34_0), base.gameObject, null);
	}

	// Token: 0x06000076 RID: 118 RVA: 0x0000429C File Offset: 0x0000249C
	private void OnDisable()
	{
		Timing.KillCoroutines(base.gameObject);
	}

	// Token: 0x06000077 RID: 119 RVA: 0x000042AC File Offset: 0x000024AC
	private void FixedUpdate()
	{
		this._currentKnockbackVelocity = Vector2.MoveTowards(this._currentKnockbackVelocity, Vector2.zero, this._knockbackFalloff * Time.fixedDeltaTime);
		if (this._path.corners.Length < 2)
		{
			return;
		}
		bool flag = false;
		using (List<BoolSO>.Enumerator enumerator = this._blockers.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.value)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			this._rigidbody.velocity = this._rigidbody.velocity.Copy(new float?(0f), null);
			return;
		}
		Vector2 vector = this._pathfindOrigin.DirTo(this._path.corners[1]);
		float num = Mathf.Sign(vector.x);
		if (Mathf.Abs(vector.x) < this._requiredXAmountForMovement)
		{
			num = 0f;
		}
		if (this.isGrounded)
		{
			if (vector.y > this._jumpCutoff && !this._isOnJumpCooldown)
			{
				Timing.RunCoroutineSingleton(this._Jump(), base.gameObject, this._uuidJump, SingletonBehavior.Abort);
			}
			else
			{
				Timing.KillCoroutines(base.gameObject, this._uuidJump);
			}
		}
		float num2 = this._speedWithVariation;
		if (this._hardOrdinaryPursuit && DifficultyManager.IsHard)
		{
			num2 *= DifficultyManager.Tuning.chaseSpeed;
		}
		this._rigidbody.velocity = this._rigidbody.velocity.Copy(new float?(num * num2), null) + Vector2.right * this._currentKnockbackVelocity.x;
		if (vector.y < this._dropdownCutoff)
		{
			Timing.RunCoroutineSingleton(this._JumpDown().CancelWith(base.gameObject), this.GetHashCode().ToString() + "_JumpDown", SingletonBehavior.Overwrite);
		}
		this._lastValidPosition = this._entity.position;
	}

	// Token: 0x06000078 RID: 120 RVA: 0x000044B8 File Offset: 0x000026B8
	private IEnumerator<float> _JumpDown()
	{
		this._entity.gameObject.layer = AI_Walker._layerGroundNoPlatform.Value;
		yield return Timing.WaitForSeconds(this._dropdownTime);
		this._entity.gameObject.layer = AI_Walker._layerGround.Value;
		yield break;
	}

	// Token: 0x06000079 RID: 121 RVA: 0x000044C7 File Offset: 0x000026C7
	private IEnumerator<float> _Jump()
	{
		yield return Timing.WaitForSeconds(this._jumpDelay);
		float? num2;
		if (this._blockers.Any<BoolSO>((BoolSO x) => x.value))
		{
			Rigidbody2D rigidbody = this._rigidbody;
			Vector2 velocity = this._rigidbody.velocity;
			float? num = new float?(0f);
			num2 = null;
			rigidbody.velocity = velocity.Copy(num, num2);
			yield break;
		}
		Rigidbody2D rigidbody2 = this._rigidbody;
		Vector2 velocity2 = this._rigidbody.velocity;
		num2 = new float?(this._jumpForce);
		rigidbody2.velocity = velocity2.Copy(null, num2);
		Timing.DoDelayDo(this._jumpCooldown, delegate
		{
			this._isOnJumpCooldown = true;
		}, delegate
		{
			this._isOnJumpCooldown = false;
		}, base.gameObject, this.GetHashCode().ToString() + "JumpCooldown", SingletonBehavior.Overwrite);
		yield break;
	}

	// Token: 0x0600007A RID: 122 RVA: 0x000044D6 File Offset: 0x000026D6
	public void Knockback(KnockbackRequest dto)
	{
		this._currentKnockbackVelocity = dto.force * this._knockbackMultiplier;
		this._rigidbody.velocity += this._currentKnockbackVelocity;
	}

	// Token: 0x0600007C RID: 124 RVA: 0x000045BC File Offset: 0x000027BC
	[CompilerGenerated]
	private void <OnEnable>g__UpdatePath|34_0()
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

	// Token: 0x0400008D RID: 141
	[SerializeField]
	private float _speed = 1f;

	// Token: 0x0400008E RID: 142
	[SerializeField]
	private bool _hardOrdinaryPursuit;

	// Token: 0x0400008F RID: 143
	[SerializeField]
	private float _speedVariation = 0.03f;

	// Token: 0x04000090 RID: 144
	[SerializeField]
	private float _requiredXAmountForMovement = 0.1f;

	// Token: 0x04000091 RID: 145
	[SerializeField]
	private float _jumpCutoff = 0.8f;

	// Token: 0x04000092 RID: 146
	[SerializeField]
	private float _jumpForce = 5f;

	// Token: 0x04000093 RID: 147
	[SerializeField]
	private float _jumpCooldown = 1f;

	// Token: 0x04000094 RID: 148
	[SerializeField]
	private float _jumpDelay = 0.35f;

	// Token: 0x04000095 RID: 149
	[SerializeField]
	private FloatRef _updateFrequency;

	// Token: 0x04000096 RID: 150
	[SerializeField]
	private float _dropdownCutoff = -0.8f;

	// Token: 0x04000097 RID: 151
	[SerializeField]
	private float _dropdownTime = 1f;

	// Token: 0x04000098 RID: 152
	[SerializeField]
	private float _knockbackMultiplier = 1f;

	// Token: 0x04000099 RID: 153
	[SerializeField]
	private float _knockbackFalloff = 5f;

	// Token: 0x0400009A RID: 154
	[SerializeField]
	private float _heightOffset = 0.5f;

	// Token: 0x0400009B RID: 155
	[SerializeField]
	private Vector2Ref _destination;

	// Token: 0x0400009C RID: 156
	[SerializeField]
	private Rigidbody2D _rigidbody;

	// Token: 0x0400009D RID: 157
	[SerializeField]
	private Transform _pathfindOrigin;

	// Token: 0x0400009E RID: 158
	[SerializeField]
	private CircleCollider2D _groundCheckCollider;

	// Token: 0x0400009F RID: 159
	[SerializeField]
	private List<BoolSO> _blockers;

	// Token: 0x040000A0 RID: 160
	[SerializeField]
	private NavAreaMask _navMeshAreaMask = new NavAreaMask();

	// Token: 0x040000A1 RID: 161
	private NavMeshPath _path;

	// Token: 0x040000A2 RID: 162
	private Vector3 _lastValidPosition;

	// Token: 0x040000A3 RID: 163
	private Vector2 _currentKnockbackVelocity;

	// Token: 0x040000A4 RID: 164
	private float _speedWithVariation;

	// Token: 0x040000A5 RID: 165
	[SerializeField]
	private bool _debugDrawPath;

	// Token: 0x040000A6 RID: 166
	private Collider2D[] _groundCheckResult = new Collider2D[8];

	// Token: 0x040000A7 RID: 167
	private bool _isOnJumpCooldown;

	// Token: 0x040000A8 RID: 168
	private string _uuidJump;

	// Token: 0x040000A9 RID: 169
	private static int? _layerGroundNoPlatform;

	// Token: 0x040000AA RID: 170
	private static int? _layerGround;

	// Token: 0x040000AB RID: 171
	private Entity _entity;
}
