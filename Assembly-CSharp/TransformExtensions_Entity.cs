using System;
using UnityEngine;

// Token: 0x02000062 RID: 98
public static class TransformExtensions_Entity
{
	// Token: 0x0600030A RID: 778 RVA: 0x00010695 File Offset: 0x0000E895
	public static void CopyPosition(this Transform target, Component componentToCopy)
	{
		target.transform.CopyPosition(componentToCopy);
	}
}
