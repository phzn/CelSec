using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

// Token: 0x02000141 RID: 321
public static class UIHelper
{
	// Token: 0x060008B0 RID: 2224 RVA: 0x000245D4 File Offset: 0x000227D4
	public static bool IsPointerOverUI(Vector2 position)
	{
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current)
		{
			position = position
		};
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(pointerEventData, list);
		return list.Count > 0;
	}
}
