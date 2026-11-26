using System;
using UnityEngine;

// Token: 0x02000072 RID: 114
[RequireComponent(typeof(Canvas))]
public class FitCanvasToCamera : MonoBehaviour
{
	// Token: 0x06000387 RID: 903 RVA: 0x00011A05 File Offset: 0x0000FC05
	private void Start()
	{
		if (this.targetCamera == null)
		{
			Debug.LogError("Target camera not assigned.");
			base.enabled = false;
			return;
		}
		this.canvasRect = base.GetComponent<RectTransform>();
		this.UpdateCanvasSize();
	}

	// Token: 0x06000388 RID: 904 RVA: 0x00011A39 File Offset: 0x0000FC39
	private void LateUpdate()
	{
		this.UpdateCanvasSize();
	}

	// Token: 0x06000389 RID: 905 RVA: 0x00011A44 File Offset: 0x0000FC44
	private void UpdateCanvasSize()
	{
		if (this.targetCamera.orthographic)
		{
			float num = 2f * this.targetCamera.orthographicSize;
			float num2 = num * this.targetCamera.aspect;
			this.canvasRect.sizeDelta = new Vector2(num2, num);
			this.canvasRect.localScale = Vector3.one;
			this.canvasRect.localPosition = new Vector3(0f, 0f, this.canvasRect.localPosition.z);
			return;
		}
		Debug.LogError("Target camera is not orthographic.");
	}

	// Token: 0x0400031F RID: 799
	public Camera targetCamera;

	// Token: 0x04000320 RID: 800
	private RectTransform canvasRect;
}
