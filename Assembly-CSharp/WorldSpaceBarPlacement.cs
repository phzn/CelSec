using System;
using UnityEngine;

// Token: 0x02000140 RID: 320
public static class WorldSpaceBarPlacement
{
	// Token: 0x060008AE RID: 2222 RVA: 0x00024500 File Offset: 0x00022700
	public static void ApplyOffset(Transform playerRoot, float offset)
	{
		if (playerRoot == null)
		{
			return;
		}
		UI_PlayerStruggleComponent componentInChildren = playerRoot.GetComponentInChildren<UI_PlayerStruggleComponent>(true);
		if (componentInChildren != null)
		{
			componentInChildren.SetHeightOffset(offset);
		}
		StruggleEnemyHealthBarComponent componentInChildren2 = playerRoot.GetComponentInChildren<StruggleEnemyHealthBarComponent>(true);
		if (componentInChildren2 != null)
		{
			componentInChildren2.SetHeightOffset(offset);
		}
	}

	// Token: 0x060008AF RID: 2223 RVA: 0x00024548 File Offset: 0x00022748
	public static bool TryGetActiveArtTop(Transform artRoot, out float top)
	{
		top = float.NegativeInfinity;
		if (artRoot == null)
		{
			return false;
		}
		bool flag = false;
		foreach (Renderer renderer in artRoot.GetComponentsInChildren<Renderer>(true))
		{
			if (!(renderer == null) && renderer.enabled && renderer.gameObject.activeInHierarchy)
			{
				if (renderer.bounds.max.y > top)
				{
					top = renderer.bounds.max.y;
				}
				flag = true;
			}
		}
		return flag;
	}
}
