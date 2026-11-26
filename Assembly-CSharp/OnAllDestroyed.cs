using System;
using System.Collections.Generic;
using ExtEvents;
using UnityEngine;

// Token: 0x0200016B RID: 363
public class OnAllDestroyed : MonoBehaviour
{
	// Token: 0x0600099D RID: 2461 RVA: 0x000273FC File Offset: 0x000255FC
	private void LateUpdate()
	{
		if (this._hasBeenInvoked)
		{
			return;
		}
		this.gameObjects.RemoveAll((GameObject item) => item == null);
		if (this.gameObjects.Count <= 0)
		{
			ExtEvent response = this._response;
			if (response != null)
			{
				response.Invoke();
			}
			this._hasBeenInvoked = true;
		}
	}

	// Token: 0x04000825 RID: 2085
	[SerializeField]
	private List<GameObject> gameObjects = new List<GameObject>();

	// Token: 0x04000826 RID: 2086
	[SerializeField]
	private ExtEvent _response;

	// Token: 0x04000827 RID: 2087
	private bool _hasBeenInvoked;
}
