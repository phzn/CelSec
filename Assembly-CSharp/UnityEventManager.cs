using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000150 RID: 336
public class UnityEventManager : MonoBehaviour
{
	// Token: 0x060008EC RID: 2284 RVA: 0x000253DA File Offset: 0x000235DA
	private void Start()
	{
		this._lastScreenWidth = Screen.width;
		this._lastScreenHeight = Screen.height;
	}

	// Token: 0x060008ED RID: 2285 RVA: 0x000253F4 File Offset: 0x000235F4
	private void Update()
	{
		if (this._lastScreenWidth != Screen.width || this._lastScreenHeight != Screen.height)
		{
			this._lastScreenWidth = Screen.width;
			this._lastScreenHeight = Screen.height;
			EventSO<Void> onResolutionChange = this._OnResolutionChange;
			if (onResolutionChange == null)
			{
				return;
			}
			onResolutionChange.Invoke();
		}
	}

	// Token: 0x0400077A RID: 1914
	[SerializeField]
	private EventSO<Void> _OnResolutionChange;

	// Token: 0x0400077B RID: 1915
	private int _lastScreenWidth;

	// Token: 0x0400077C RID: 1916
	private int _lastScreenHeight;
}
