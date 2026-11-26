using System;
using UnityEngine;

// Token: 0x02000077 RID: 119
[RequireComponent(typeof(Canvas))]
[ExecuteAlways]
public class ForceCanvasScaleToDefaultFullscreen : MonoBehaviour
{
	// Token: 0x060003A4 RID: 932 RVA: 0x000121F4 File Offset: 0x000103F4
	private void Update()
	{
		if (this._rectTransform == null)
		{
			this._rectTransform = base.GetComponent<RectTransform>();
		}
		if (this._rectTransform.localScale != Vector3.one)
		{
			this._rectTransform.localScale = Vector3.one;
		}
		if (this._rectTransform.anchorMin != Vector2.zero)
		{
			this._rectTransform.anchorMin = Vector2.zero;
		}
		if (this._rectTransform.anchorMax != Vector2.one)
		{
			this._rectTransform.anchorMax = Vector2.one;
		}
		if (this._rectTransform.offsetMin != Vector2.zero)
		{
			this._rectTransform.offsetMin = Vector2.zero;
		}
		if (this._rectTransform.offsetMax != Vector2.zero)
		{
			this._rectTransform.offsetMax = Vector2.zero;
		}
	}

	// Token: 0x04000331 RID: 817
	[SerializeField]
	private RectTransform _rectTransform;
}
