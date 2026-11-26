using System;
using UnityEngine;

// Token: 0x02000064 RID: 100
public static class ComponentExtensions_Entity
{
	// Token: 0x0600030C RID: 780 RVA: 0x000106CB File Offset: 0x0000E8CB
	public static Entity Entity(this Component component)
	{
		Entity entity = component.gameObject.Entity();
		if (entity == null)
		{
			throw new NullReferenceException(component.name + " is not part of an entity.");
		}
		return entity;
	}

	// Token: 0x0600030D RID: 781 RVA: 0x000106F2 File Offset: 0x0000E8F2
	public static bool TryGetEntity(this Component component, out Entity entity)
	{
		entity = component.GetComponentInParent<Entity>(true);
		return entity != null;
	}
}
