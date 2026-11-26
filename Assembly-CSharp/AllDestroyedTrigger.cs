using System;
using System.Collections.Generic;
using ExtEvents;
using Sirenix.OdinInspector;
using UnityEngine;

// Token: 0x02000002 RID: 2
public class AllDestroyedTrigger : MonoBehaviour
{
	// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
	private void Update()
	{
		if (this._hasBeenInvoked)
		{
			return;
		}
		this._targets.RemoveAll((GameObject x) => x == null);
		if (this._targets.Count <= 0)
		{
			this._hasBeenInvoked = true;
			ExtEvent onAllDestroyed = this._onAllDestroyed;
			if (onAllDestroyed == null)
			{
				return;
			}
			onAllDestroyed.Invoke();
		}
	}

	// Token: 0x04000001 RID: 1
	[SerializeField]
	[RequiredListLength(MinLength = 1, PrefabKind = PrefabKind.InstanceInScene)]
	private List<GameObject> _targets;

	// Token: 0x04000002 RID: 2
	[SerializeField]
	private ExtEvent _onAllDestroyed;

	// Token: 0x04000003 RID: 3
	private bool _hasBeenInvoked;
}
