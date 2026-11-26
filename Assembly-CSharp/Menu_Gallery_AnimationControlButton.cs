using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020000AF RID: 175
public class Menu_Gallery_AnimationControlButton : MonoBehaviour
{
	// Token: 0x170000CD RID: 205
	// (get) Token: 0x06000528 RID: 1320 RVA: 0x0001815F File Offset: 0x0001635F
	// (set) Token: 0x06000529 RID: 1321 RVA: 0x00018167 File Offset: 0x00016367
	public Button button { get; private set; }

	// Token: 0x170000CE RID: 206
	// (get) Token: 0x0600052A RID: 1322 RVA: 0x00018170 File Offset: 0x00016370
	// (set) Token: 0x0600052B RID: 1323 RVA: 0x00018178 File Offset: 0x00016378
	public Image selectedImage { get; private set; }

	// Token: 0x14000027 RID: 39
	// (add) Token: 0x0600052C RID: 1324 RVA: 0x00018184 File Offset: 0x00016384
	// (remove) Token: 0x0600052D RID: 1325 RVA: 0x000181BC File Offset: 0x000163BC
	public event Action<Menu_Gallery_AnimationControlButton> OnManagedClick;

	// Token: 0x14000028 RID: 40
	// (add) Token: 0x0600052E RID: 1326 RVA: 0x000181F4 File Offset: 0x000163F4
	// (remove) Token: 0x0600052F RID: 1327 RVA: 0x0001822C File Offset: 0x0001642C
	public event Action OnClick;

	// Token: 0x06000530 RID: 1328 RVA: 0x00018261 File Offset: 0x00016461
	private void OnEnable()
	{
		this.button.onClick.AddListener(delegate
		{
			Action<Menu_Gallery_AnimationControlButton> onManagedClick = this.OnManagedClick;
			if (onManagedClick == null)
			{
				return;
			}
			onManagedClick(this);
		});
		this.button.onClick.AddListener(delegate
		{
			Action onClick = this.OnClick;
			if (onClick == null)
			{
				return;
			}
			onClick();
		});
	}

	// Token: 0x06000531 RID: 1329 RVA: 0x0001829B File Offset: 0x0001649B
	private void OnDisable()
	{
		this.button.onClick.RemoveAllListeners();
	}
}
