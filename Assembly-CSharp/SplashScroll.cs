using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

// Token: 0x0200017A RID: 378
public class SplashScroll : MonoBehaviour
{
	// Token: 0x060009DF RID: 2527 RVA: 0x00028B5C File Offset: 0x00026D5C
	private void Start()
	{
		if (this.uiImage == null)
		{
			this.uiImage = base.GetComponent<RectTransform>();
		}
		this.uiImage.localScale = this.startScale;
		this.uiImage.DOScale(this.endScale, this.duration).SetEase(this.easeType);
	}

	// Token: 0x04000873 RID: 2163
	[Header("Target")]
	public RectTransform uiImage;

	// Token: 0x04000874 RID: 2164
	[Header("Zoom Settings")]
	public Vector3 startScale = Vector3.zero;

	// Token: 0x04000875 RID: 2165
	public Vector3 endScale = Vector3.one;

	// Token: 0x04000876 RID: 2166
	[Header("Timing")]
	public float duration = 3f;

	// Token: 0x04000877 RID: 2167
	public Ease easeType = Ease.OutCubic;
}
