using System;
using System.Collections.Generic;
using System.Linq;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000B5 RID: 181
public class Menu_Gallery_OutfitSelectionButtons : MonoBehaviour, ILoggable
{
	// Token: 0x170000D5 RID: 213
	// (get) Token: 0x06000555 RID: 1365 RVA: 0x00018C46 File Offset: 0x00016E46
	// (set) Token: 0x06000556 RID: 1366 RVA: 0x00018C4E File Offset: 0x00016E4E
	public bool debugMessages { get; private set; }

	// Token: 0x06000557 RID: 1367 RVA: 0x00018C58 File Offset: 0x00016E58
	private void OnEnable()
	{
		foreach (OutfitSlot outfitSlot in this._outfitButtons)
		{
			outfitSlot.OnClicked += this.HandleOutfitSlotClick;
		}
		OutfitSlot outfitSlot2 = this._outfitButtons.FirstOrDefault<OutfitSlot>();
		foreach (OutfitSlot outfitSlot3 in this._outfitButtons)
		{
			this.Log(string.Format("Checking saved outfit: {0}. Result: {1}", outfitSlot3.outfitID, this._save.GetInt(outfitSlot3.outfitID, 0)), "OnEnable");
			if (this._save.GetInt(outfitSlot3.outfitID, 0) == 1)
			{
				outfitSlot2 = outfitSlot3;
				this.Log("Found saved active outfit: " + outfitSlot3.outfitID, "OnEnable");
			}
		}
		this.HandleOutfitSlotClick(outfitSlot2);
	}

	// Token: 0x06000558 RID: 1368 RVA: 0x00018D68 File Offset: 0x00016F68
	private void OnDisable()
	{
		foreach (OutfitSlot outfitSlot in this._outfitButtons)
		{
			outfitSlot.OnClicked -= this.HandleOutfitSlotClick;
		}
	}

	// Token: 0x06000559 RID: 1369 RVA: 0x00018DC4 File Offset: 0x00016FC4
	private void HandleOutfitSlotClick(OutfitSlot clickedOutfitButton)
	{
		this._equippedEquipables.Clear();
		this._equippedEquipables.AddRange(clickedOutfitButton.outfitSO);
		foreach (OutfitSlot outfitSlot in this._outfitButtons)
		{
			int num = ((outfitSlot == clickedOutfitButton) ? 1 : 0);
			this._save.SetInt(outfitSlot.outfitID, num);
		}
		foreach (OutfitSlot outfitSlot2 in this._outfitButtons)
		{
			outfitSlot2.SetIsActive(outfitSlot2 == clickedOutfitButton);
		}
	}

	// Token: 0x04000464 RID: 1124
	[SerializeField]
	private List<OutfitSlot> _outfitButtons;

	// Token: 0x04000465 RID: 1125
	[SerializeField]
	private ListSO<EquipableSelection> _equippedEquipables;

	// Token: 0x04000466 RID: 1126
	[SerializeField]
	private SaveSO _save;
}
