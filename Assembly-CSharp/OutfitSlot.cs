using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using WorkflowSO;

// Token: 0x020000BE RID: 190
public class OutfitSlot : MonoBehaviour
{
	// Token: 0x170000E1 RID: 225
	// (get) Token: 0x06000598 RID: 1432 RVA: 0x00019A4B File Offset: 0x00017C4B
	// (set) Token: 0x06000599 RID: 1433 RVA: 0x00019A53 File Offset: 0x00017C53
	public string outfitID { get; private set; } = "OutfitA";

	// Token: 0x170000E2 RID: 226
	// (get) Token: 0x0600059A RID: 1434 RVA: 0x00019A5C File Offset: 0x00017C5C
	// (set) Token: 0x0600059B RID: 1435 RVA: 0x00019A64 File Offset: 0x00017C64
	public ListSO<EquipableSelection> outfitSO { get; private set; }

	// Token: 0x14000029 RID: 41
	// (add) Token: 0x0600059C RID: 1436 RVA: 0x00019A70 File Offset: 0x00017C70
	// (remove) Token: 0x0600059D RID: 1437 RVA: 0x00019AA8 File Offset: 0x00017CA8
	public event Action<OutfitSlot> OnClicked;

	// Token: 0x0600059E RID: 1438 RVA: 0x00019ADD File Offset: 0x00017CDD
	private void OnEnable()
	{
		this._button.onClick.AddListener(new UnityAction(this.InvokeOnClicked));
	}

	// Token: 0x0600059F RID: 1439 RVA: 0x00019AFB File Offset: 0x00017CFB
	private void OnDisable()
	{
		this._button.onClick.RemoveListener(new UnityAction(this.InvokeOnClicked));
	}

	// Token: 0x060005A0 RID: 1440 RVA: 0x00019B19 File Offset: 0x00017D19
	public void SetIsActive(bool isActive)
	{
		if (isActive)
		{
			this._activeButtonImage.gameObject.SetActive(true);
			return;
		}
		this._activeButtonImage.gameObject.SetActive(false);
	}

	// Token: 0x060005A1 RID: 1441 RVA: 0x00019B41 File Offset: 0x00017D41
	private void InvokeOnClicked()
	{
		Action<OutfitSlot> onClicked = this.OnClicked;
		if (onClicked == null)
		{
			return;
		}
		onClicked(this);
	}

	// Token: 0x040004AE RID: 1198
	[SerializeField]
	private Button _button;

	// Token: 0x040004AF RID: 1199
	[SerializeField]
	private Image _activeButtonImage;
}
