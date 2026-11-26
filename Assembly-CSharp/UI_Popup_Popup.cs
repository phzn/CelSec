using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000148 RID: 328
public class UI_Popup_Popup : MonoBehaviour
{
	// Token: 0x17000154 RID: 340
	// (get) Token: 0x060008C9 RID: 2249 RVA: 0x00024BFC File Offset: 0x00022DFC
	// (set) Token: 0x060008CA RID: 2250 RVA: 0x00024C04 File Offset: 0x00022E04
	public TextMeshProUGUI label { get; private set; }

	// Token: 0x17000155 RID: 341
	// (get) Token: 0x060008CB RID: 2251 RVA: 0x00024C0D File Offset: 0x00022E0D
	// (set) Token: 0x060008CC RID: 2252 RVA: 0x00024C15 File Offset: 0x00022E15
	public Image icon { get; private set; }

	// Token: 0x060008CD RID: 2253 RVA: 0x00024C1E File Offset: 0x00022E1E
	public void FadeOutAfterDelay(float delay, float duration)
	{
		this._canvasGroup.DOFade(0f, duration).SetDelay(delay).OnComplete(delegate
		{
			Object.Destroy(base.gameObject);
		});
	}

	// Token: 0x04000762 RID: 1890
	[SerializeField]
	private CanvasGroup _canvasGroup;
}
