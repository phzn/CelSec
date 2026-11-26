using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using WorkflowSO;

// Token: 0x0200006D RID: 109
public class EquipableSlot : MonoBehaviour
{
	// Token: 0x1700008E RID: 142
	// (get) Token: 0x06000360 RID: 864 RVA: 0x00011045 File Offset: 0x0000F245
	// (set) Token: 0x06000361 RID: 865 RVA: 0x0001104D File Offset: 0x0000F24D
	public bool isLocked { get; private set; }

	// Token: 0x1700008F RID: 143
	// (get) Token: 0x06000362 RID: 866 RVA: 0x00011056 File Offset: 0x0000F256
	// (set) Token: 0x06000363 RID: 867 RVA: 0x0001105E File Offset: 0x0000F25E
	public bool isEquipped { get; private set; }

	// Token: 0x17000090 RID: 144
	// (get) Token: 0x06000364 RID: 868 RVA: 0x00011067 File Offset: 0x0000F267
	// (set) Token: 0x06000365 RID: 869 RVA: 0x0001106F File Offset: 0x0000F26F
	public Equipable equipable { get; private set; }

	// Token: 0x14000013 RID: 19
	// (add) Token: 0x06000366 RID: 870 RVA: 0x00011078 File Offset: 0x0000F278
	// (remove) Token: 0x06000367 RID: 871 RVA: 0x000110B0 File Offset: 0x0000F2B0
	public event Action<EquipableSlot> OnClicked;

	// Token: 0x06000368 RID: 872 RVA: 0x000110E8 File Offset: 0x0000F2E8
	private void OnEnable()
	{
		this.UpdateSlot();
		this._equippedEquipables.OnChange_Register(new Action<ListSO<EquipableSelection>>(this.UpdateSlot));
		this._ownedEquipables.OnChange_Register(new Action<ListSO<Equipable>>(this.UpdateSlot));
		this._button.onClick.AddListener(new UnityAction(this.InvokeOnClicked));
	}

	// Token: 0x06000369 RID: 873 RVA: 0x00011148 File Offset: 0x0000F348
	private void OnDisable()
	{
		this._equippedEquipables.OnChange_Unregister(new Action<ListSO<EquipableSelection>>(this.UpdateSlot));
		this._ownedEquipables.OnChange_Unregister(new Action<ListSO<Equipable>>(this.UpdateSlot));
		this._button.onClick.RemoveListener(new UnityAction(this.InvokeOnClicked));
	}

	// Token: 0x0600036A RID: 874 RVA: 0x000111A0 File Offset: 0x0000F3A0
	public void Fill(Equipable equipable)
	{
		this._icon.sprite = equipable.icon;
		EquipableColor equipableColor = equipable as EquipableColor;
		if (equipableColor != null)
		{
			this._icon.color = equipableColor.slotsAndColor.color;
		}
		else
		{
			this._icon.color = Color.white;
		}
		this.equipable = equipable;
		this.UpdateSlot();
	}

	// Token: 0x0600036B RID: 875 RVA: 0x000111FD File Offset: 0x0000F3FD
	public void Clear()
	{
		this._icon.sprite = null;
		this._icon.color = Color.clear;
		this.equipable = null;
		this.UpdateSlot();
	}

	// Token: 0x0600036C RID: 876 RVA: 0x00011228 File Offset: 0x0000F428
	private void UpdateSlot(ListSO<Equipable> _)
	{
		this.UpdateSlot();
	}

	// Token: 0x0600036D RID: 877 RVA: 0x00011230 File Offset: 0x0000F430
	private void UpdateSlot(ListSO<EquipableSelection> _)
	{
		this.UpdateSlot();
	}

	// Token: 0x0600036E RID: 878 RVA: 0x00011238 File Offset: 0x0000F438
	private void UpdateSlot()
	{
		this.isLocked = this.equipable != null && !this.equipable.isCustom && !this._ownedEquipables.Contains(this.equipable);
		this.isEquipped = this.equipable != null && this._equippedEquipables.Any<EquipableSelection>((EquipableSelection x) => x.equipable == this.equipable && (!(this.equipable is EquipableColor) || !x.useCustomColor));
		if (this.equipable != null && this.isLocked)
		{
			this._priceLabel.text = this.equipable.price.ToString();
		}
		this._equippedGO.SetActive(this.isEquipped);
		this._lockedGO.SetActive(this.isLocked);
	}

	// Token: 0x0600036F RID: 879 RVA: 0x00011304 File Offset: 0x0000F504
	private void InvokeOnClicked()
	{
		Action<EquipableSlot> onClicked = this.OnClicked;
		if (onClicked == null)
		{
			return;
		}
		onClicked(this);
	}

	// Token: 0x040002FF RID: 767
	[SerializeField]
	private Image _icon;

	// Token: 0x04000300 RID: 768
	[SerializeField]
	private GameObject _equippedGO;

	// Token: 0x04000301 RID: 769
	[SerializeField]
	private GameObject _lockedGO;

	// Token: 0x04000302 RID: 770
	[SerializeField]
	private ListSO<EquipableSelection> _equippedEquipables;

	// Token: 0x04000303 RID: 771
	[SerializeField]
	private ListSO<Equipable> _ownedEquipables;

	// Token: 0x04000304 RID: 772
	[SerializeField]
	private TextMeshProUGUI _priceLabel;

	// Token: 0x04000305 RID: 773
	[SerializeField]
	private Button _button;
}
