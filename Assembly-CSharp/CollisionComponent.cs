using System;
using System.Collections.Generic;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000032 RID: 50
public class CollisionComponent : MonoBehaviour
{
	// Token: 0x06000136 RID: 310 RVA: 0x00007798 File Offset: 0x00005998
	private void OnEnable()
	{
		foreach (KeyValuePair<Entity, Collider2D> keyValuePair in CollisionComponent._activeCollidersByEntity)
		{
			Entity key = keyValuePair.Key;
			if (!this._entitiesToCollideWith.Contains(key.id))
			{
				Physics2D.IgnoreCollision(keyValuePair.Value, this._collider);
			}
		}
		CollisionComponent._activeCollidersByEntity.Add(this._entity, this._collider);
	}

	// Token: 0x06000137 RID: 311 RVA: 0x00007828 File Offset: 0x00005A28
	private void OnDisable()
	{
		CollisionComponent._activeCollidersByEntity.Remove(this._entity);
	}

	// Token: 0x04000163 RID: 355
	private static Dictionary<Entity, Collider2D> _activeCollidersByEntity = new Dictionary<Entity, Collider2D>();

	// Token: 0x04000164 RID: 356
	[SerializeField]
	private List<StringSO> _entitiesToCollideWith;

	// Token: 0x04000165 RID: 357
	[SerializeField]
	private Collider2D _collider;

	// Token: 0x04000166 RID: 358
	[SerializeField]
	private Entity _entity;
}
