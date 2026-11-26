using System;
using System.Collections.Generic;
using System.Linq;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000023 RID: 35
public class Bullet : MonoBehaviour, ILoggable
{
	// Token: 0x17000011 RID: 17
	// (get) Token: 0x060000C8 RID: 200 RVA: 0x000054D0 File Offset: 0x000036D0
	// (set) Token: 0x060000C9 RID: 201 RVA: 0x000054D8 File Offset: 0x000036D8
	public bool debugMessages { get; private set; }

	// Token: 0x060000CA RID: 202 RVA: 0x000054E1 File Offset: 0x000036E1
	private void Start()
	{
		this._previousPosition = this._originPosition.value;
		this._startPosition = base.transform.position;
	}

	// Token: 0x060000CB RID: 203 RVA: 0x0000550C File Offset: 0x0000370C
	public void Initialize(Vector2 velocity, int damage, int penetrations, int bounces, float range, float knockback, Team team)
	{
		this._totalPenetrations = penetrations;
		this._velocity = velocity;
		this._damage = damage;
		this._penetrationsRemaining = penetrations;
		this._bouncesRemaining = bounces;
		this._team = new Team?(team);
		this._range = range;
		this._knockback = knockback;
		this._trailRenderer.AddPosition(base.transform.position);
		this._trailRenderer.AddPosition(base.transform.position);
	}

	// Token: 0x060000CC RID: 204 RVA: 0x00005588 File Offset: 0x00003788
	private void FixedUpdate()
	{
		if (this._startPosition.DistanceTo(this) > this._range)
		{
			Object.Destroy(base.gameObject);
		}
		Vector2 vector = base.transform.position + this._velocity * Time.fixedDeltaTime;
		Vector2 vector2 = this._previousPosition.To(vector);
		float magnitude = vector2.magnitude;
		if (magnitude > 0f)
		{
			foreach (RaycastHit2D raycastHit2D in Physics2D.RaycastAll(this._previousPosition, vector2, magnitude, this._collisionMask | this._bounceMask | this._penetrationMask))
			{
				this.DebugDrawCircle(raycastHit2D.point, 0.2f, 20, Color.red);
				float num = magnitude - raycastHit2D.distance;
				bool flag = this._bounceMask.Contains(raycastHit2D.collider.gameObject.layer);
				bool flag2 = raycastHit2D.collider != this._lastBounceCollider;
				bool flag3 = Time.time > this._lastBounceTime + this._sameColliderBounceCooldown;
				if (flag && this._bouncesRemaining > 0 && (flag2 || flag3))
				{
					this.HandleBounce(raycastHit2D, num);
					this._previousPosition = base.transform.position;
					return;
				}
				if (this._collisionMask.Contains(raycastHit2D.collider.gameObject.layer))
				{
					this.Log("Hit " + raycastHit2D.collider.gameObject.name + ", a stopping collider - destroying bullet", "FixedUpdate");
					this._trailRenderer.SetPosition(this._trailRenderer.positionCount - 1, raycastHit2D.point);
					this.HandleDestruction(raycastHit2D);
					return;
				}
				bool flag4 = this._penetrationMask.Contains(raycastHit2D.collider.gameObject.layer);
				bool flag5 = !this._penetratedColliders.Contains(raycastHit2D.collider.gameObject);
				if (flag4 && flag5)
				{
					this.Log("Hit " + raycastHit2D.collider.gameObject.name + ", a collider that can be penetrated - handle penetration", "FixedUpdate");
					this.HandlePenetration(raycastHit2D);
					if (this._isDestroyed)
					{
						return;
					}
				}
			}
			base.transform.position = vector;
		}
		this._previousPosition = base.transform.position;
	}

	// Token: 0x060000CD RID: 205 RVA: 0x00005804 File Offset: 0x00003A04
	private void HandleBounce(RaycastHit2D hit, float remainingDistance)
	{
		this.Log(string.Format("Hit {0}. Bounces left: {1}", hit.collider.name, this._bouncesRemaining), "HandleBounce");
		this._bouncesRemaining--;
		Vector2 vector = Vector2.Reflect(this._velocity, hit.normal);
		this._velocity = vector;
		Vector2 vector2 = hit.point + vector.normalized * remainingDistance;
		base.transform.position = vector2;
		this._lastBounceCollider = hit.collider;
		this._lastBounceTime = Time.time;
		this._trailRenderer.SetPosition(this._trailRenderer.positionCount - 1, hit.point);
		Event<Void> onBounce = this._onBounce;
		if (onBounce != null)
		{
			onBounce.Invoke();
		}
		this.Log(string.Format("Bounced, remaining bounces: {0}", this._bouncesRemaining), "HandleBounce");
	}

	// Token: 0x060000CE RID: 206 RVA: 0x00005900 File Offset: 0x00003B00
	private void HandlePenetration(RaycastHit2D hit)
	{
		Entity componentInParent = hit.collider.GetComponentInParent<Entity>();
		List<IKnockbackable> list;
		if (componentInParent != null && hit.collider.Entity().TryGetAll<IKnockbackable>(out list))
		{
			list.ForEach(delegate(IKnockbackable x)
			{
				x.Knockback(new KnockbackRequest(this._velocity.normalized * this._knockback));
			});
		}
		List<BloodParticleHaver> list2;
		if (componentInParent != null && componentInParent.TryGetAll<BloodParticleHaver>(out list2))
		{
			list2.Where<BloodParticleHaver>((BloodParticleHaver x) => x.isActiveAndEnabled).ForEach<BloodParticleHaver>(delegate(BloodParticleHaver x)
			{
				x.PlayAtPosition(hit.point, this._velocity.normalized);
			});
		}
		IDamageable damageable;
		if (hit.collider.TryGetComponent<IDamageable>(out damageable))
		{
			Team team = damageable.team;
			Team? team2 = this._team;
			if (!((team == team2.GetValueOrDefault()) & (team2 != null)))
			{
				this.Log(string.Format("Damaged {0} with {1} damage. Penetrations left: {2}", hit.collider.name, this._damage, this._penetrationsRemaining - 1), "HandlePenetration");
				team2 = this._team;
				Team team3 = Team.Player;
				if ((team2.GetValueOrDefault() == team3) & (team2 != null))
				{
					Damageable damageable2 = damageable as Damageable;
					if (damageable2 != null)
					{
						damageable2.HitByPlayerProjectile(-this._damage, null, false);
						goto IL_016B;
					}
				}
				damageable.ChangeHealth(-this._damage, null, false);
				IL_016B:
				Event<Void> onHitDamage = this._onHitDamage;
				if (onHitDamage != null)
				{
					onHitDamage.Invoke();
				}
				this._trailRenderer.SetPosition(this._trailRenderer.positionCount - 1, hit.point);
				this._penetrationsRemaining--;
				if (this._penetrationsRemaining <= 0)
				{
					this.Log("No more penetrations, destroying bullet", "HandlePenetration");
					this.HandleDestruction(hit);
					return;
				}
				Event<Void> onPenetrate = this._onPenetrate;
				if (onPenetrate != null)
				{
					onPenetrate.Invoke();
				}
			}
		}
		this._penetratedColliders.Add(hit.collider.gameObject);
		Entity entity;
		List<Collider2D> list3;
		if (hit.collider.TryGetEntity(out entity) && entity.TryGetAll<Collider2D>(out list3))
		{
			foreach (Collider2D collider2D in list3)
			{
				this._penetratedColliders.Add(collider2D.gameObject);
			}
		}
	}

	// Token: 0x060000CF RID: 207 RVA: 0x00005B84 File Offset: 0x00003D84
	private void HandleDestruction(RaycastHit2D hit)
	{
		this._velocity = Vector2.zero;
		IDamageable damageable;
		if (!hit.collider.TryGetComponent<IDamageable>(out damageable))
		{
			Event<Void> onHit = this._onHit;
			if (onHit != null)
			{
				onHit.Invoke();
			}
		}
		this._isDestroyed = true;
		base.transform.position = hit.point;
		Object.Destroy(base.gameObject);
	}

	// Token: 0x060000D0 RID: 208 RVA: 0x00005BE8 File Offset: 0x00003DE8
	private void DebugDrawCircle(Vector2 position, float radius, int segments, Color color)
	{
		float num = 360f / (float)segments;
		Vector3 vector = position + new Vector2(radius, 0f);
		for (int i = 1; i <= segments; i++)
		{
			float num2 = (float)i * num * 0.017453292f;
			Vector3 vector2 = position + new Vector2(Mathf.Cos(num2) * radius, Mathf.Sin(num2) * radius);
			Debug.DrawLine(vector, vector2, color, 0.1f);
			vector = vector2;
		}
	}

	// Token: 0x040000EA RID: 234
	[SerializeField]
	private LayerMask _collisionMask;

	// Token: 0x040000EB RID: 235
	[SerializeField]
	private LayerMask _bounceMask;

	// Token: 0x040000EC RID: 236
	[SerializeField]
	private LayerMask _penetrationMask;

	// Token: 0x040000ED RID: 237
	[SerializeField]
	private float _sameColliderBounceCooldown = 0.1f;

	// Token: 0x040000EE RID: 238
	[SerializeField]
	private Event<Void> _onPenetrate;

	// Token: 0x040000EF RID: 239
	[SerializeField]
	private Event<Void> _onHit;

	// Token: 0x040000F0 RID: 240
	[SerializeField]
	private Event<Void> _onBounce;

	// Token: 0x040000F1 RID: 241
	[SerializeField]
	private Event<Void> _onHitDamage;

	// Token: 0x040000F2 RID: 242
	[SerializeField]
	private TrailRenderer _trailRenderer;

	// Token: 0x040000F3 RID: 243
	[SerializeField]
	private Vector2SO _originPosition;

	// Token: 0x040000F4 RID: 244
	private int _totalPenetrations;

	// Token: 0x040000F5 RID: 245
	private int _damage;

	// Token: 0x040000F6 RID: 246
	private int _penetrationsRemaining = 1;

	// Token: 0x040000F7 RID: 247
	private int _bouncesRemaining = 1;

	// Token: 0x040000F8 RID: 248
	private float _range;

	// Token: 0x040000F9 RID: 249
	private float _knockback;

	// Token: 0x040000FA RID: 250
	private Team? _team;

	// Token: 0x040000FB RID: 251
	private Vector2 _previousPosition;

	// Token: 0x040000FC RID: 252
	private Vector2 _velocity;

	// Token: 0x040000FD RID: 253
	private Collider2D _lastBounceCollider;

	// Token: 0x040000FE RID: 254
	private HashSet<GameObject> _penetratedColliders = new HashSet<GameObject>();

	// Token: 0x040000FF RID: 255
	private float _lastBounceTime = float.NegativeInfinity;

	// Token: 0x04000100 RID: 256
	private Vector2 _startPosition;

	// Token: 0x04000102 RID: 258
	private bool _isDestroyed;
}
