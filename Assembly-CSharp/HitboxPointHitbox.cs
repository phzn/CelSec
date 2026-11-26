using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000087 RID: 135
public class HitboxPointHitbox : MonoBehaviour
{
	// Token: 0x06000434 RID: 1076 RVA: 0x00013EF6 File Offset: 0x000120F6
	private void OnValidate()
	{
		this.UpdateHitboxPoints();
		this.SyncCollidersWithHitboxPoints();
	}

	// Token: 0x06000435 RID: 1077 RVA: 0x00013F04 File Offset: 0x00012104
	private void Update()
	{
		this.UpdateColliders();
	}

	// Token: 0x06000436 RID: 1078 RVA: 0x00013F0C File Offset: 0x0001210C
	private void UpdateHitboxPoints()
	{
		List<HitboxPoint> list;
		if (this.Entity().TryGetAll<HitboxPoint>(out list))
		{
			this._hitboxPoints.Clear();
			this._hitboxPoints.AddRange(list);
		}
	}

	// Token: 0x06000437 RID: 1079 RVA: 0x00013F40 File Offset: 0x00012140
	private void SyncCollidersWithHitboxPoints()
	{
		while (this._colliders.Count < this._hitboxPoints.Count)
		{
			CircleCollider2D circleCollider2D = base.gameObject.AddComponent<CircleCollider2D>();
			circleCollider2D.isTrigger = true;
			this._colliders.Add(circleCollider2D);
		}
		while (this._colliders.Count > this._hitboxPoints.Count)
		{
			Object.DestroyImmediate(this._colliders[this._colliders.Count - 1]);
			this._colliders.RemoveAt(this._colliders.Count - 1);
		}
	}

	// Token: 0x06000438 RID: 1080 RVA: 0x00013FD8 File Offset: 0x000121D8
	private void UpdateColliders()
	{
		for (int i = 0; i < this._hitboxPoints.Count; i++)
		{
			if (i < this._colliders.Count)
			{
				HitboxPoint hitboxPoint = this._hitboxPoints[i];
				CircleCollider2D circleCollider2D = this._colliders[i];
				circleCollider2D.radius = hitboxPoint._radius;
				circleCollider2D.offset = base.transform.InverseTransformPoint(hitboxPoint.offsetPosition);
			}
		}
	}

	// Token: 0x06000439 RID: 1081 RVA: 0x00014050 File Offset: 0x00012250
	private void ReloadColliders()
	{
		Collider2D[] components = base.GetComponents<Collider2D>();
		for (int i = 0; i < components.Length; i++)
		{
			Object.DestroyImmediate(components[i]);
		}
		foreach (CircleCollider2D circleCollider2D in this._colliders)
		{
			Object.DestroyImmediate(circleCollider2D);
		}
		this._colliders.Clear();
		this.UpdateHitboxPoints();
		this.SyncCollidersWithHitboxPoints();
		this.UpdateColliders();
	}

	// Token: 0x0400037D RID: 893
	[SerializeField]
	private List<HitboxPoint> _hitboxPoints = new List<HitboxPoint>();

	// Token: 0x0400037E RID: 894
	[SerializeField]
	private List<CircleCollider2D> _colliders = new List<CircleCollider2D>();
}
