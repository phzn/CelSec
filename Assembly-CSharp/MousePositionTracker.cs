using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000169 RID: 361
public class MousePositionTracker : MonoBehaviour
{
	// Token: 0x06000996 RID: 2454 RVA: 0x0002728C File Offset: 0x0002548C
	private void Update()
	{
		Vector2 vector = Input.mousePosition;
		this._mouseScreenPosition.value = vector;
		Vector2 vector2 = Camera.main.ScreenToWorldPoint(vector);
		this._mouseWorldPosition.value = vector2;
	}

	// Token: 0x0400081D RID: 2077
	[SerializeField]
	private Vector2SO _mouseWorldPosition;

	// Token: 0x0400081E RID: 2078
	[SerializeField]
	private Vector2SO _mouseScreenPosition;
}
