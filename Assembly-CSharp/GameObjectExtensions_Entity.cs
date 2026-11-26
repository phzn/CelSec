using System;
using UnityEngine;

// Token: 0x02000063 RID: 99
public static class GameObjectExtensions_Entity
{
	// Token: 0x0600030B RID: 779 RVA: 0x000106A3 File Offset: 0x0000E8A3
	public static Entity Entity(this GameObject go)
	{
		Entity componentInParent = go.GetComponentInParent<Entity>(true);
		if (componentInParent == null)
		{
			throw new NullReferenceException(go.name + " is not part of an entity.");
		}
		return componentInParent;
	}
}
