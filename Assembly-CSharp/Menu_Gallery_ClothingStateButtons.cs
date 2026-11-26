using System;
using System.Collections.Generic;
using System.Linq;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000B2 RID: 178
public class Menu_Gallery_ClothingStateButtons : MonoBehaviour, ILoggable
{
	// Token: 0x170000D2 RID: 210
	// (get) Token: 0x06000544 RID: 1348 RVA: 0x000188C6 File Offset: 0x00016AC6
	// (set) Token: 0x06000545 RID: 1349 RVA: 0x000188CE File Offset: 0x00016ACE
	public bool debugMessages { get; private set; }

	// Token: 0x06000546 RID: 1350 RVA: 0x000188D7 File Offset: 0x00016AD7
	private void OnEnable()
	{
		this._currentPlayerClothing.OnChange_Register(new Action<ListSO<ClothingPiece>>(this.UpdateButtons));
		this.UpdateButtons();
	}

	// Token: 0x06000547 RID: 1351 RVA: 0x000188F6 File Offset: 0x00016AF6
	private void OnDisable()
	{
		this._currentPlayerClothing.OnChange_Unregister(new Action<ListSO<ClothingPiece>>(this.UpdateButtons));
		this.ClearButtons();
	}

	// Token: 0x06000548 RID: 1352 RVA: 0x00018915 File Offset: 0x00016B15
	private void UpdateButtons(ListSO<ClothingPiece> _)
	{
		this.UpdateButtons();
	}

	// Token: 0x06000549 RID: 1353 RVA: 0x00018920 File Offset: 0x00016B20
	private void UpdateButtons()
	{
		this.ClearButtons();
		List<ClothingPiece> list = this._currentPlayerClothing.Where<ClothingPiece>((ClothingPiece clothing) => clothing.so.isBreakable).ToList<ClothingPiece>();
		for (int i = 0; i < list.Count; i++)
		{
			Menu_Gallery_ClothingStateButton menu_Gallery_ClothingStateButton = this._clothingStateButtons[i];
			this.Log("Adding button for " + list[i].so.name + " to " + menu_Gallery_ClothingStateButton.name, "UpdateButtons");
			EquipablePart equipable = list[i].so;
			menu_Gallery_ClothingStateButton.button.onClick.AddListener(delegate
			{
				this.Log("Cycling '" + equipable.name + "'", "UpdateButtons");
				EventSO<StringSO> requestCycleClothingDurabilityOnLayer = this._requestCycleClothingDurabilityOnLayer;
				if (requestCycleClothingDurabilityOnLayer == null)
				{
					return;
				}
				requestCycleClothingDurabilityOnLayer.Invoke(equipable.layer);
			});
			menu_Gallery_ClothingStateButton.icon.sprite = equipable.icon;
			menu_Gallery_ClothingStateButton.icon.color = Color.white;
		}
	}

	// Token: 0x0600054A RID: 1354 RVA: 0x00018A1C File Offset: 0x00016C1C
	private void ClearButtons()
	{
		this.Log("", "ClearButtons");
		foreach (Menu_Gallery_ClothingStateButton menu_Gallery_ClothingStateButton in this._clothingStateButtons)
		{
			menu_Gallery_ClothingStateButton.button.onClick.RemoveAllListeners();
			menu_Gallery_ClothingStateButton.icon.sprite = null;
			menu_Gallery_ClothingStateButton.icon.color = Color.clear;
		}
	}

	// Token: 0x04000459 RID: 1113
	[SerializeField]
	private RuntimeListSO<ClothingPiece> _currentPlayerClothing;

	// Token: 0x0400045A RID: 1114
	[SerializeField]
	private List<Menu_Gallery_ClothingStateButton> _clothingStateButtons;

	// Token: 0x0400045B RID: 1115
	[SerializeField]
	private EventSO<StringSO> _requestCycleClothingDurabilityOnLayer;
}
