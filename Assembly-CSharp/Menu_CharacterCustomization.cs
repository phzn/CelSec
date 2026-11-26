using System;
using System.Collections.Generic;
using System.Linq;
using QuickLog;
using UnityEngine;
using UnityEngine.UI;
using WorkflowSO;

// Token: 0x020000AC RID: 172
public class Menu_CharacterCustomization : MonoBehaviour, ILoggable
{
	// Token: 0x170000C9 RID: 201
	// (get) Token: 0x060004F2 RID: 1266 RVA: 0x00016C12 File Offset: 0x00014E12
	// (set) Token: 0x060004F3 RID: 1267 RVA: 0x00016C1A File Offset: 0x00014E1A
	public bool debugMessages { get; private set; }

	// Token: 0x170000CA RID: 202
	// (get) Token: 0x060004F4 RID: 1268 RVA: 0x00016C24 File Offset: 0x00014E24
	private IEnumerable<Equipable> AllEquipables
	{
		get
		{
			if (!(this._customEquipables != null))
			{
				return this._allEquipables;
			}
			return this._allEquipables.Concat<Equipable>(this._customEquipables);
		}
	}

	// Token: 0x060004F5 RID: 1269 RVA: 0x00016C59 File Offset: 0x00014E59
	private void OnEnable()
	{
		if (this._colorPicker == null)
		{
			return;
		}
		this._colorPicker.OnColorChanged += this.HandleCustomColorChanged;
	}

	// Token: 0x060004F6 RID: 1270 RVA: 0x00016C81 File Offset: 0x00014E81
	private void OnDisable()
	{
		if (this._colorPicker == null)
		{
			return;
		}
		this._colorPicker.OnColorChanged -= this.HandleCustomColorChanged;
	}

	// Token: 0x060004F7 RID: 1271 RVA: 0x00016CAC File Offset: 0x00014EAC
	public void ShowSlots(StringSO layerToShow)
	{
		this._currentlyShownLayer = layerToShow;
		this.Log(layerToShow.value, "ShowSlots");
		foreach (EquipableSlot equipableSlot in this._equipableSlots)
		{
			equipableSlot.OnClicked -= this.HandleEquipableSlotClick;
			equipableSlot.Clear();
		}
		this._equipableSlots.First<EquipableSlot>().GetComponent<Button>().Select();
		Menu_CharacterCustomization_TabButton menu_CharacterCustomization_TabButton = null;
		foreach (Menu_CharacterCustomization_TabButton menu_CharacterCustomization_TabButton2 in this._tabButtons)
		{
			bool flag = menu_CharacterCustomization_TabButton2.layerID == layerToShow;
			menu_CharacterCustomization_TabButton2.SetAsSelected(flag);
			if (flag)
			{
				menu_CharacterCustomization_TabButton = menu_CharacterCustomization_TabButton2;
			}
		}
		this._currentlySelectedTabButtonIndex = this._tabButtons.IndexOf(menu_CharacterCustomization_TabButton);
		List<Equipable> list = this.AllEquipables.Where<Equipable>(delegate(Equipable equipable)
		{
			EquipableColor equipableColor = equipable as EquipableColor;
			if (equipableColor == null || !(equipableColor.colorLayer == layerToShow))
			{
				EquipablePart equipablePart = equipable as EquipablePart;
				return equipablePart != null && equipablePart.partLayer == layerToShow;
			}
			return true;
		}).ToList<Equipable>();
		int num = 0;
		while (num < list.Count && num < this._equipableSlots.Count)
		{
			EquipableSlot equipableSlot2 = this._equipableSlots[num];
			equipableSlot2.Fill(list[num]);
			equipableSlot2.OnClicked += this.HandleEquipableSlotClick;
			num++;
		}
		this.UpdateTypeSlots();
		this.UpdateColorAndTextureSlots();
		this.UpdateOutfitSlots();
	}

	// Token: 0x060004F8 RID: 1272 RVA: 0x00016E48 File Offset: 0x00015048
	private void UpdateColorAndTextureSlots()
	{
		foreach (ColorSlot colorSlot in this._colorSlots)
		{
			colorSlot.OnClicked -= this.HandleColorSlotClick;
			colorSlot.Clear();
		}
		foreach (TextureSlot textureSlot in this._textureSlots)
		{
			textureSlot.OnClicked -= this.HandleTextureSlotClick;
			textureSlot.Clear();
		}
		EquipableSelection currentEquipableSelection = this.GetCurrentEquipableSelection();
		this.SyncColorPicker();
		EquipablePart equipablePart = ((currentEquipableSelection != null) ? currentEquipableSelection.equipable : null) as EquipablePart;
		if (equipablePart == null)
		{
			return;
		}
		if (equipablePart.typeVariants[currentEquipableSelection.typeVariant].textureVariants.Count <= 1 && equipablePart.colors.Count <= 1)
		{
			return;
		}
		if (equipablePart.colors.Count >= this._colorSlots.Count)
		{
			throw new Exception(string.Format("Tried to fill more color slots than available. Available: {0}, Required: {1}", this._colorSlots.Count, equipablePart.colors.Count));
		}
		List<EquipablePartTextureVariant> textureVariants = equipablePart.typeVariants[currentEquipableSelection.typeVariant].textureVariants;
		this.Log("Selected part has " + textureVariants.Count.ToString() + " texture variants.", "UpdateColorAndTextureSlots");
		for (int i = 0; i < textureVariants.Count; i++)
		{
			EquipablePartTextureVariant equipablePartTextureVariant = textureVariants[i];
			TextureSlot textureSlot2 = this._textureSlots[i];
			textureSlot2.Fill(equipablePartTextureVariant);
			textureSlot2.OnClicked += this.HandleTextureSlotClick;
			for (int j = 0; j < equipablePart.colors.Count; j++)
			{
				Color color = equipablePart.colors[j];
				ColorSlot colorSlot2 = this._colorSlots[j];
				colorSlot2.Fill(j, color);
				colorSlot2.OnClicked += this.HandleColorSlotClick;
			}
		}
	}

	// Token: 0x060004F9 RID: 1273 RVA: 0x00017078 File Offset: 0x00015278
	private void UpdateTypeSlots()
	{
		foreach (TypeSlot typeSlot in this._typeSlots)
		{
			typeSlot.OnClicked -= this.HandleTypeSlotClick;
			typeSlot.Clear();
		}
		EquipableSelection currentEquipableSelection = this.GetCurrentEquipableSelection();
		EquipablePart equipablePart = ((currentEquipableSelection != null) ? currentEquipableSelection.equipable : null) as EquipablePart;
		if (equipablePart != null)
		{
			int num = 0;
			while (num < equipablePart.typeVariants.Count && num < this._typeSlots.Count)
			{
				TypeSlot typeSlot2 = this._typeSlots[num];
				typeSlot2.Fill(equipablePart.typeVariants[num]);
				typeSlot2.OnClicked += this.HandleTypeSlotClick;
				num++;
			}
		}
	}

	// Token: 0x060004FA RID: 1274 RVA: 0x00017148 File Offset: 0x00015348
	private void UpdateOutfitSlots()
	{
		OutfitSlot outfitSlot = null;
		foreach (OutfitSlot outfitSlot2 in this._outfitButtons)
		{
			if (this._save.GetInt(outfitSlot2.outfitID, 0) == 1)
			{
				outfitSlot = outfitSlot2;
				break;
			}
		}
		if (outfitSlot == null && this._outfitButtons.Any<OutfitSlot>())
		{
			this.Log("No outfit saved as active, defaulting to first one.", "UpdateOutfitSlots");
			outfitSlot = this._outfitButtons.First<OutfitSlot>();
			this.HandleOutfitSlotClick(outfitSlot);
			return;
		}
		if (outfitSlot != null)
		{
			this.SetActiveOutfit(outfitSlot.outfitSO);
		}
		foreach (OutfitSlot outfitSlot3 in this._outfitButtons)
		{
			outfitSlot3.OnClicked -= this.HandleOutfitSlotClick;
			outfitSlot3.OnClicked += this.HandleOutfitSlotClick;
			bool flag = outfitSlot3.outfitSO == this._currentlySelectedOutfit;
			outfitSlot3.SetIsActive(flag);
		}
	}

	// Token: 0x060004FB RID: 1275 RVA: 0x00017274 File Offset: 0x00015474
	public void ShowNextTab()
	{
		int num = (this._currentlySelectedTabButtonIndex + 1) % this._tabButtons.Count;
		Menu_CharacterCustomization_TabButton menu_CharacterCustomization_TabButton = this._tabButtons[num];
		this.ShowSlots(menu_CharacterCustomization_TabButton.layerID);
	}

	// Token: 0x060004FC RID: 1276 RVA: 0x000172B0 File Offset: 0x000154B0
	public void ShowPreviousTab()
	{
		int num = (this._currentlySelectedTabButtonIndex - 1 + this._tabButtons.Count) % this._tabButtons.Count;
		Menu_CharacterCustomization_TabButton menu_CharacterCustomization_TabButton = this._tabButtons[num];
		this.ShowSlots(menu_CharacterCustomization_TabButton.layerID);
	}

	// Token: 0x060004FD RID: 1277 RVA: 0x000172F8 File Offset: 0x000154F8
	private void HandleEquipableSlotClick(EquipableSlot clickedSlot)
	{
		EquipableSelection currentEquipableSelection = this.GetCurrentEquipableSelection();
		if (currentEquipableSelection != null && currentEquipableSelection.equipable == clickedSlot.equipable && currentEquipableSelection.useCustomColor)
		{
			this.UpdateEquipableSelection(currentEquipableSelection.equipable, currentEquipableSelection.typeVariant, currentEquipableSelection.textureVariant, currentEquipableSelection.colorVariant, false, currentEquipableSelection.customColor);
			this.UpdateTypeSlots();
			this.UpdateColorAndTextureSlots();
			return;
		}
		if (!clickedSlot.isEquipped)
		{
			if (clickedSlot.isLocked)
			{
				Event<Equipable> onEquipableUnlockFail_InsufficientGems = this._OnEquipableUnlockFail_InsufficientGems;
				if (onEquipableUnlockFail_InsufficientGems == null)
				{
					return;
				}
				onEquipableUnlockFail_InsufficientGems.Invoke(clickedSlot.equipable);
				return;
			}
			else
			{
				this.AttemptSwap(clickedSlot);
			}
		}
		if (clickedSlot.isLocked)
		{
			return;
		}
		this.UpdateTypeSlots();
		this.UpdateColorAndTextureSlots();
	}

	// Token: 0x060004FE RID: 1278 RVA: 0x000173A0 File Offset: 0x000155A0
	private void HandleTypeSlotClick(TypeSlot clickedTypeSlot)
	{
		EquipableSelection currentEquipableSelection = this.GetCurrentEquipableSelection();
		EquipablePart equipablePart = ((currentEquipableSelection != null) ? currentEquipableSelection.equipable : null) as EquipablePart;
		if (equipablePart != null && currentEquipableSelection != null)
		{
			int num = equipablePart.typeVariants.IndexOf(clickedTypeSlot.typeVariant);
			this.UpdateEquipableSelection(currentEquipableSelection.equipable, num, 0, 0, currentEquipableSelection.useCustomColor, currentEquipableSelection.customColor);
			this.UpdateColorAndTextureSlots();
		}
	}

	// Token: 0x060004FF RID: 1279 RVA: 0x00017400 File Offset: 0x00015600
	private void HandleTextureSlotClick(TextureSlot clickedTextureSlot)
	{
		EquipableSelection currentEquipableSelection = this.GetCurrentEquipableSelection();
		EquipablePart equipablePart = ((currentEquipableSelection != null) ? currentEquipableSelection.equipable : null) as EquipablePart;
		if (equipablePart != null && currentEquipableSelection != null)
		{
			int num = equipablePart.typeVariants[currentEquipableSelection.typeVariant].textureVariants.IndexOf(clickedTextureSlot.textureVariant);
			this.UpdateEquipableSelection(currentEquipableSelection.equipable, currentEquipableSelection.typeVariant, num, currentEquipableSelection.colorVariant, currentEquipableSelection.useCustomColor, currentEquipableSelection.customColor);
		}
	}

	// Token: 0x06000500 RID: 1280 RVA: 0x00017474 File Offset: 0x00015674
	private void HandleColorSlotClick(ColorSlot clickedColorSlot)
	{
		EquipableSelection currentEquipableSelection = this.GetCurrentEquipableSelection();
		if (currentEquipableSelection == null)
		{
			return;
		}
		this.UpdateEquipableSelection(currentEquipableSelection.equipable, currentEquipableSelection.typeVariant, currentEquipableSelection.textureVariant, clickedColorSlot.colorVariant);
		this.SyncColorPicker();
	}

	// Token: 0x06000501 RID: 1281 RVA: 0x000174B0 File Offset: 0x000156B0
	private void HandleOutfitSlotClick(OutfitSlot clickedOutfitButton)
	{
		this.SetActiveOutfit(clickedOutfitButton.outfitSO);
		foreach (OutfitSlot outfitSlot in this._outfitButtons)
		{
			int num = ((outfitSlot == clickedOutfitButton) ? 1 : 0);
			this._save.SetInt(outfitSlot.outfitID, num);
			this.Log(string.Format("Set {0} to {1}", outfitSlot.outfitID, num), "HandleOutfitSlotClick");
		}
		this.UpdateOutfitSlots();
	}

	// Token: 0x06000502 RID: 1282 RVA: 0x00017550 File Offset: 0x00015750
	private void SetActiveOutfit(ListSO<EquipableSelection> outfitPartList)
	{
		this.Log("Setting active outfit: " + outfitPartList.name, "SetActiveOutfit");
		this._currentlySelectedOutfit = outfitPartList;
		this._equippedEquipables.Clear();
		this._equippedEquipables.AddRange(outfitPartList);
		this.UpdateTypeSlots();
		this.UpdateColorAndTextureSlots();
	}

	// Token: 0x06000503 RID: 1283 RVA: 0x000175A4 File Offset: 0x000157A4
	private void AttemptSwap(EquipableSlot clickedSlot)
	{
		if (this._equippedEquipables.Select<EquipableSelection, Equipable>((EquipableSelection x) => x.equipable).Contains(clickedSlot.equipable))
		{
			throw new Exception("Tried to equip already equipped item. Something broken!");
		}
		Equipable existingEquipableInSameLayer = this._equippedEquipables.Select<EquipableSelection, Equipable>((EquipableSelection x) => x.equipable).FirstOrDefault<Equipable>((Equipable x) => x.layer == clickedSlot.equipable.layer);
		if (existingEquipableInSameLayer != null)
		{
			this._equippedEquipables.RemoveAll((EquipableSelection x) => x.equipable == existingEquipableInSameLayer);
			this._currentlySelectedOutfit.RemoveAll((EquipableSelection x) => x.equipable == existingEquipableInSameLayer);
			this.Log("Unequipped " + existingEquipableInSameLayer.name + " because it covered the same layer as " + clickedSlot.equipable.name, "AttemptSwap");
		}
		if (clickedSlot.equipable.partCount <= 0)
		{
			Event<Equipable> onEquipableUnequiped = this._OnEquipableUnequiped;
			if (onEquipableUnequiped != null)
			{
				onEquipableUnequiped.Invoke(existingEquipableInSameLayer);
			}
			this.Log(string.Format("Equipped unequip slot for layer {0}", clickedSlot.equipable.layer), "AttemptSwap");
			return;
		}
		EquipableSelection equipableSelection = new EquipableSelection(clickedSlot.equipable, 0, 0, 0);
		this._equippedEquipables.Add(equipableSelection);
		this._currentlySelectedOutfit.Add(equipableSelection);
		Event<Equipable> onEquipableSwapped = this._OnEquipableSwapped;
		if (onEquipableSwapped != null)
		{
			onEquipableSwapped.Invoke(clickedSlot.equipable);
		}
		this.Log("Equipped " + clickedSlot.equipable.name, "AttemptSwap");
	}

	// Token: 0x06000504 RID: 1284 RVA: 0x00017774 File Offset: 0x00015974
	private void UpdateEquipableSelection(Equipable equipable, int typeVariant, int textureVariant, int colorVariant)
	{
		this.UpdateEquipableSelection(equipable, typeVariant, textureVariant, colorVariant, false, Color.white);
	}

	// Token: 0x06000505 RID: 1285 RVA: 0x00017788 File Offset: 0x00015988
	private void UpdateEquipableSelection(Equipable equipable, int typeVariant, int textureVariant, int colorVariant, bool useCustomColor, Color customColor)
	{
		this._equippedEquipables.RemoveAll((EquipableSelection x) => x.equipable.layer == this._currentlyShownLayer);
		this._currentlySelectedOutfit.RemoveAll((EquipableSelection x) => x.equipable.layer == this._currentlyShownLayer);
		EquipableSelection equipableSelection = new EquipableSelection(equipable, typeVariant, textureVariant, colorVariant, useCustomColor, customColor);
		this._equippedEquipables.Add(equipableSelection);
		this._currentlySelectedOutfit.Add(equipableSelection);
	}

	// Token: 0x06000506 RID: 1286 RVA: 0x000177EC File Offset: 0x000159EC
	private void HandleCustomColorChanged(Color color)
	{
		EquipableSelection currentEquipableSelection = this.GetCurrentEquipableSelection();
		if (currentEquipableSelection == null)
		{
			return;
		}
		this.UpdateEquipableSelection(currentEquipableSelection.equipable, currentEquipableSelection.typeVariant, currentEquipableSelection.textureVariant, currentEquipableSelection.colorVariant, true, color);
	}

	// Token: 0x06000507 RID: 1287 RVA: 0x00017824 File Offset: 0x00015A24
	private void SyncColorPicker()
	{
		if (this._colorPicker == null)
		{
			return;
		}
		EquipableSelection currentEquipableSelection = this.GetCurrentEquipableSelection();
		bool flag = currentEquipableSelection != null;
		if (flag)
		{
			Equipable equipable = currentEquipableSelection.equipable;
			bool flag2;
			if (!(equipable is EquipableColor))
			{
				EquipablePart equipablePart = equipable as EquipablePart;
				flag2 = equipablePart != null && equipablePart.colors.Count > 0;
			}
			else
			{
				flag2 = true;
			}
			flag = flag2;
		}
		bool flag3 = flag;
		flag = currentEquipableSelection != null;
		if (flag)
		{
			Equipable equipable = currentEquipableSelection.equipable;
			bool flag2;
			if (!(equipable is EquipableColor))
			{
				EquipablePart equipablePart2 = equipable as EquipablePart;
				flag2 = equipablePart2 != null && equipablePart2.targetSlots != null && equipablePart2.targetSlots.Count > 0;
			}
			else
			{
				flag2 = true;
			}
			flag = flag2;
		}
		bool flag4 = flag;
		this._colorPicker.gameObject.SetActive(flag4);
		this._colorPicker.SetInteractable(flag3);
		if (flag3)
		{
			this._colorPicker.SetColor(currentEquipableSelection.GetTintColor());
		}
	}

	// Token: 0x06000508 RID: 1288 RVA: 0x0001791A File Offset: 0x00015B1A
	private EquipableSelection GetCurrentEquipableSelection()
	{
		return this._equippedEquipables.FirstOrDefault<EquipableSelection>((EquipableSelection x) => x.equipable.layer == this._currentlyShownLayer);
	}

	// Token: 0x04000419 RID: 1049
	[SerializeField]
	private ListSO<Equipable> _allEquipables;

	// Token: 0x0400041A RID: 1050
	[SerializeField]
	private ListSO<Equipable> _customEquipables;

	// Token: 0x0400041B RID: 1051
	[SerializeField]
	private ListSO<Equipable> _ownedEquipables;

	// Token: 0x0400041C RID: 1052
	[SerializeField]
	private ListSO<EquipableSelection> _equippedEquipables;

	// Token: 0x0400041D RID: 1053
	[SerializeField]
	private List<EquipableSlot> _equipableSlots;

	// Token: 0x0400041E RID: 1054
	[SerializeField]
	private List<ColorSlot> _colorSlots;

	// Token: 0x0400041F RID: 1055
	[SerializeField]
	private List<TypeSlot> _typeSlots;

	// Token: 0x04000420 RID: 1056
	[SerializeField]
	private List<TextureSlot> _textureSlots;

	// Token: 0x04000421 RID: 1057
	[SerializeField]
	private List<OutfitSlot> _outfitButtons;

	// Token: 0x04000422 RID: 1058
	[SerializeField]
	private List<Menu_CharacterCustomization_TabButton> _tabButtons;

	// Token: 0x04000423 RID: 1059
	[SerializeField]
	private ListSO<EquipableSelection> _currentlySelectedOutfit;

	// Token: 0x04000424 RID: 1060
	[SerializeField]
	private Event<Equipable> _OnEquipableSwapped;

	// Token: 0x04000425 RID: 1061
	[SerializeField]
	private Event<Equipable> _OnEquipableUnequiped;

	// Token: 0x04000426 RID: 1062
	[SerializeField]
	private Event<Equipable> _OnEquipableUnlocked;

	// Token: 0x04000427 RID: 1063
	[SerializeField]
	private Event<Equipable> _OnEquipableUnlockFail_InsufficientGems;

	// Token: 0x04000428 RID: 1064
	[SerializeField]
	private FloatSO _playerCurrentGems;

	// Token: 0x04000429 RID: 1065
	[SerializeField]
	private SaveSO _save;

	// Token: 0x0400042A RID: 1066
	[SerializeField]
	private Menu_CharacterCustomization_ColorPicker _colorPicker;

	// Token: 0x0400042C RID: 1068
	private int _currentlySelectedTabButtonIndex;

	// Token: 0x0400042D RID: 1069
	private StringSO _currentlyShownLayer;
}
