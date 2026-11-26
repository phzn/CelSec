using System;
using System.Collections.Generic;
using System.Linq;
using ExtEvents;
using UnityEngine;

// Token: 0x0200016C RID: 364
public class OnObjectsStateCheck : MonoBehaviour
{
	// Token: 0x0600099F RID: 2463 RVA: 0x00027476 File Offset: 0x00025676
	private void LateUpdate()
	{
		if (this._hasBeenInvoked)
		{
			return;
		}
		if (this.CheckConditions())
		{
			ExtEvent response = this._response;
			if (response != null)
			{
				response.Invoke();
			}
			this._hasBeenInvoked = true;
		}
	}

	// Token: 0x060009A0 RID: 2464 RVA: 0x000274A4 File Offset: 0x000256A4
	private bool CheckConditions()
	{
		if (this.gameObjects.Count == 0)
		{
			return false;
		}
		if (this._condition.HasFlag(OnObjectsStateCheck.CheckCondition.AllDisabled))
		{
			if (this.gameObjects.All<GameObject>((GameObject x) => x != null && !x.activeInHierarchy))
			{
				return true;
			}
		}
		if (this._condition.HasFlag(OnObjectsStateCheck.CheckCondition.AllEnabled))
		{
			if (this.gameObjects.All<GameObject>((GameObject x) => x != null && x.activeInHierarchy))
			{
				return true;
			}
		}
		if (this._condition.HasFlag(OnObjectsStateCheck.CheckCondition.AllDestroyed))
		{
			if (this.gameObjects.All<GameObject>((GameObject x) => x == null))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060009A1 RID: 2465 RVA: 0x00027593 File Offset: 0x00025793
	public void ResetTrigger()
	{
		this._hasBeenInvoked = false;
	}

	// Token: 0x04000828 RID: 2088
	[SerializeField]
	private List<GameObject> gameObjects = new List<GameObject>();

	// Token: 0x04000829 RID: 2089
	[SerializeField]
	private OnObjectsStateCheck.CheckCondition _condition = OnObjectsStateCheck.CheckCondition.AllDisabled;

	// Token: 0x0400082A RID: 2090
	[SerializeField]
	private ExtEvent _response;

	// Token: 0x0400082B RID: 2091
	private bool _hasBeenInvoked;

	// Token: 0x0200027C RID: 636
	[Flags]
	public enum CheckCondition
	{
		// Token: 0x04000BD0 RID: 3024
		AllDisabled = 1,
		// Token: 0x04000BD1 RID: 3025
		AllEnabled = 2,
		// Token: 0x04000BD2 RID: 3026
		AllDestroyed = 4
	}
}
