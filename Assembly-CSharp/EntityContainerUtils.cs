using System;
using System.Linq;
using UnityEngine;

// Token: 0x02000094 RID: 148
public static class EntityContainerUtils
{
	// Token: 0x06000481 RID: 1153 RVA: 0x000159CC File Offset: 0x00013BCC
	public static IEntityContainer FindContainerContainingEntity(Entity entity)
	{
		return Object.FindObjectsOfType<MonoBehaviour>().OfType<IEntityContainer>().FirstOrDefault<IEntityContainer>((IEntityContainer x) => x.entities.Contains(entity));
	}
}
