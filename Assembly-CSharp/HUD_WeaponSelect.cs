using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using MEC;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200008F RID: 143
public class HUD_WeaponSelect : MonoBehaviour, ILoggable
{
	// Token: 0x170000AF RID: 175
	// (get) Token: 0x06000454 RID: 1108 RVA: 0x0001498B File Offset: 0x00012B8B
	// (set) Token: 0x06000455 RID: 1109 RVA: 0x00014993 File Offset: 0x00012B93
	public bool debugMessages { get; private set; }

	// Token: 0x06000456 RID: 1110 RVA: 0x0001499C File Offset: 0x00012B9C
	private void Awake()
	{
		this._weapons.RemoveAll((Weapon x) => x == null);
		foreach (Weapon weapon in this._weapons)
		{
			this.CreateNewWeaponHUDSlot(weapon);
		}
	}

	// Token: 0x06000457 RID: 1111 RVA: 0x00014A14 File Offset: 0x00012C14
	private void OnEnable()
	{
		this._weapons.OnAdd_Register(new Action<Weapon>(this.CreateNewWeaponHUDSlot));
		this._currentWeapon.OnChange_Register(new Action<Weapon>(this.MarkWeaponSlotAsEquiped), true);
		Timing.CallDelayed(0.1f, delegate
		{
			this._currentWeapon.OnChange_Register(new Action<Weapon>(this.ShowForDuration), false);
		});
	}

	// Token: 0x06000458 RID: 1112 RVA: 0x00014A68 File Offset: 0x00012C68
	private void OnDisable()
	{
		this._weapons.OnAdd_Unregister(new Action<Weapon>(this.CreateNewWeaponHUDSlot));
		this._currentWeapon.OnChange_Unregister(new Action<Weapon>(this.MarkWeaponSlotAsEquiped));
		this._currentWeapon.OnChange_Unregister(new Action<Weapon>(this.ShowForDuration));
	}

	// Token: 0x06000459 RID: 1113 RVA: 0x00014ABC File Offset: 0x00012CBC
	private void Update()
	{
		if (this._input.selectWeaponType1)
		{
			this.SelectWeaponTypeByIndex(0);
		}
		else if (this._input.selectWeaponType2)
		{
			this.SelectWeaponTypeByIndex(1);
		}
		else if (this._input.selectWeaponType3)
		{
			this.SelectWeaponTypeByIndex(2);
		}
		else if (this._input.selectWeaponType4)
		{
			this.SelectWeaponTypeByIndex(3);
		}
		else if (this._input.selectWeaponType5)
		{
			this.SelectWeaponTypeByIndex(4);
		}
		else if (this._input.selectWeaponType6)
		{
			this.SelectWeaponTypeByIndex(5);
		}
		else if (this._input.selectWeaponType7)
		{
			this.SelectWeaponTypeByIndex(6);
		}
		else if (this._input.selectWeaponType8)
		{
			this.SelectWeaponTypeByIndex(7);
		}
		else if (this._input.selectWeaponType9)
		{
			this.SelectWeaponTypeByIndex(8);
		}
		if (this._input.incrementWeaponType)
		{
			this.IncrementWeaponType();
		}
		else if (this._input.decrementWeaponType)
		{
			this.DecrementWeaponType();
		}
		if (this._input.incrementWeaponSlot)
		{
			this.IncrementWeaponSlot();
		}
		else if (this._input.decrementWeaponSlot)
		{
			this.DecrementWeaponSlot();
		}
		if (this._input.incrementWeapon)
		{
			this.IncrementWeapon();
			return;
		}
		if (this._input.decrementWeapon)
		{
			this.DecrementWeapon();
		}
	}

	// Token: 0x0600045A RID: 1114 RVA: 0x00014C0D File Offset: 0x00012E0D
	private bool IsSelectionBlocked()
	{
		return this._blockers.Any<BoolRef>((BoolRef x) => x.value);
	}

	// Token: 0x0600045B RID: 1115 RVA: 0x00014C3C File Offset: 0x00012E3C
	private void IncrementWeaponType()
	{
		if (this.IsSelectionBlocked())
		{
			return;
		}
		List<StringSO> list = this._weaponTypeOrder.Where<StringSO>((StringSO x) => this._slotContainersByWeaponType.ContainsKey(x.value)).ToList<StringSO>();
		if (list.Count == 0)
		{
			return;
		}
		string currentWeaponType = this._currentWeapon.value.weaponType.value;
		int num = list.FindIndex((StringSO x) => x.value == currentWeaponType);
		if (num < 0)
		{
			return;
		}
		int num2 = (num + 1) % list.Count;
		this.SelectWeaponType(list[num2].value);
	}

	// Token: 0x0600045C RID: 1116 RVA: 0x00014CD8 File Offset: 0x00012ED8
	private void DecrementWeaponType()
	{
		if (this.IsSelectionBlocked())
		{
			return;
		}
		List<StringSO> list = this._weaponTypeOrder.Where<StringSO>((StringSO x) => this._slotContainersByWeaponType.ContainsKey(x.value)).ToList<StringSO>();
		if (list.Count == 0)
		{
			return;
		}
		string currentWeaponType = this._currentWeapon.value.weaponType.value;
		int num = list.FindIndex((StringSO x) => x.value == currentWeaponType);
		if (num < 0)
		{
			return;
		}
		int num2 = (num - 1 + list.Count) % list.Count;
		this.SelectWeaponType(list[num2].value);
	}

	// Token: 0x0600045D RID: 1117 RVA: 0x00014D78 File Offset: 0x00012F78
	private void IncrementWeaponSlot()
	{
		if (this.IsSelectionBlocked())
		{
			return;
		}
		this.Log("Incrementing weapon slot for current weapon type: " + this._currentWeapon.value.weaponType.value, "IncrementWeaponSlot");
		string value = this._currentWeapon.value.weaponType.value;
		HUD_WeaponSelect_SlotContainer hud_WeaponSelect_SlotContainer;
		if (!this._slotContainersByWeaponType.TryGetValue(value, out hud_WeaponSelect_SlotContainer))
		{
			Debug.LogError("No slots found for weapon type: " + value, base.gameObject);
			return;
		}
		this._currentSlotIndex = (this._currentSlotIndex + 1) % hud_WeaponSelect_SlotContainer.heldSlots.Count;
		this.SelectSlotIndexOfType(this._currentSlotIndex, value);
	}

	// Token: 0x0600045E RID: 1118 RVA: 0x00014E1C File Offset: 0x0001301C
	private void DecrementWeaponSlot()
	{
		if (this.IsSelectionBlocked())
		{
			return;
		}
		this.Log("Decrementing weapon slot for current weapon type: " + this._currentWeapon.value.weaponType.value, "DecrementWeaponSlot");
		string value = this._currentWeapon.value.weaponType.value;
		HUD_WeaponSelect_SlotContainer hud_WeaponSelect_SlotContainer;
		if (!this._slotContainersByWeaponType.TryGetValue(value, out hud_WeaponSelect_SlotContainer))
		{
			Debug.LogError("No slots found for weapon type: " + value, base.gameObject);
			return;
		}
		this._currentSlotIndex = (this._currentSlotIndex - 1 + hud_WeaponSelect_SlotContainer.heldSlots.Count) % hud_WeaponSelect_SlotContainer.heldSlots.Count;
		this.SelectSlotIndexOfType(this._currentSlotIndex, value);
	}

	// Token: 0x0600045F RID: 1119 RVA: 0x00014ECC File Offset: 0x000130CC
	public void IncrementWeapon()
	{
		HUD_WeaponSelect.<>c__DisplayClass28_0 CS$<>8__locals1 = new HUD_WeaponSelect.<>c__DisplayClass28_0();
		CS$<>8__locals1.<>4__this = this;
		if (this.IsSelectionBlocked())
		{
			return;
		}
		HUD_WeaponSelect.<>c__DisplayClass28_0 CS$<>8__locals2 = CS$<>8__locals1;
		Weapon value = this._currentWeapon.value;
		string text;
		if (value == null)
		{
			text = null;
		}
		else
		{
			StringRef weaponType = value.weaponType;
			text = ((weaponType != null) ? weaponType.value : null);
		}
		CS$<>8__locals2.currentWeaponType = text;
		if (CS$<>8__locals1.currentWeaponType == null)
		{
			return;
		}
		HUD_WeaponSelect_SlotContainer hud_WeaponSelect_SlotContainer;
		if (!this._slotContainersByWeaponType.TryGetValue(CS$<>8__locals1.currentWeaponType, out hud_WeaponSelect_SlotContainer))
		{
			Debug.LogError("No slots found for weapon type: " + CS$<>8__locals1.currentWeaponType, base.gameObject);
			return;
		}
		if (this._currentSlotIndex < hud_WeaponSelect_SlotContainer.heldSlots.Count - 1)
		{
			this.Log("Linear Increment: Staying in type " + CS$<>8__locals1.currentWeaponType + ", moving to next slot.", "IncrementWeapon");
			this._currentSlotIndex++;
			this.SelectSlotIndexOfType(this._currentSlotIndex, CS$<>8__locals1.currentWeaponType);
			return;
		}
		List<StringSO> list = this._weaponTypeOrder.Where<StringSO>((StringSO x) => CS$<>8__locals1.<>4__this._slotContainersByWeaponType.ContainsKey(x.value)).ToList<StringSO>();
		if (list.Count == 0)
		{
			return;
		}
		int num = list.FindIndex((StringSO x) => x.value == CS$<>8__locals1.currentWeaponType);
		if (num < 0)
		{
			return;
		}
		int num2 = (num + 1) % list.Count;
		string value2 = list[num2].value;
		this.Log(string.Concat(new string[] { "Linear Increment: End of type ", CS$<>8__locals1.currentWeaponType, ". Switching to ", value2, " at index 0." }), "IncrementWeapon");
		this._currentSlotIndex = 0;
		this.SelectSlotIndexOfType(this._currentSlotIndex, value2);
	}

	// Token: 0x06000460 RID: 1120 RVA: 0x00015054 File Offset: 0x00013254
	public void DecrementWeapon()
	{
		HUD_WeaponSelect.<>c__DisplayClass29_0 CS$<>8__locals1 = new HUD_WeaponSelect.<>c__DisplayClass29_0();
		CS$<>8__locals1.<>4__this = this;
		if (this.IsSelectionBlocked())
		{
			return;
		}
		HUD_WeaponSelect.<>c__DisplayClass29_0 CS$<>8__locals2 = CS$<>8__locals1;
		Weapon value = this._currentWeapon.value;
		string text;
		if (value == null)
		{
			text = null;
		}
		else
		{
			StringRef weaponType = value.weaponType;
			text = ((weaponType != null) ? weaponType.value : null);
		}
		CS$<>8__locals2.currentWeaponType = text;
		if (CS$<>8__locals1.currentWeaponType == null)
		{
			return;
		}
		HUD_WeaponSelect_SlotContainer hud_WeaponSelect_SlotContainer;
		if (!this._slotContainersByWeaponType.TryGetValue(CS$<>8__locals1.currentWeaponType, out hud_WeaponSelect_SlotContainer))
		{
			Debug.LogError("No slots found for weapon type: " + CS$<>8__locals1.currentWeaponType, base.gameObject);
			return;
		}
		if (this._currentSlotIndex > 0)
		{
			this.Log("Linear Decrement: Staying in type " + CS$<>8__locals1.currentWeaponType + ", moving to previous slot.", "DecrementWeapon");
			this._currentSlotIndex--;
			this.SelectSlotIndexOfType(this._currentSlotIndex, CS$<>8__locals1.currentWeaponType);
			return;
		}
		List<StringSO> list = this._weaponTypeOrder.Where<StringSO>((StringSO x) => CS$<>8__locals1.<>4__this._slotContainersByWeaponType.ContainsKey(x.value)).ToList<StringSO>();
		if (list.Count == 0)
		{
			return;
		}
		int num = list.FindIndex((StringSO x) => x.value == CS$<>8__locals1.currentWeaponType);
		if (num < 0)
		{
			return;
		}
		int num2 = (num - 1 + list.Count) % list.Count;
		string value2 = list[num2].value;
		HUD_WeaponSelect_SlotContainer hud_WeaponSelect_SlotContainer2 = this._slotContainersByWeaponType[value2];
		this.Log(string.Concat(new string[] { "Linear Decrement: Start of type ", CS$<>8__locals1.currentWeaponType, ". Switching to ", value2, " at last index." }), "DecrementWeapon");
		this._currentSlotIndex = hud_WeaponSelect_SlotContainer2.heldSlots.Count - 1;
		this.SelectSlotIndexOfType(this._currentSlotIndex, value2);
	}

	// Token: 0x06000461 RID: 1121 RVA: 0x000151F4 File Offset: 0x000133F4
	private void SelectWeaponTypeByIndex(int index)
	{
		if (this.IsSelectionBlocked())
		{
			return;
		}
		int childCount = this._slotParent.childCount;
		if (index < 0 || index >= childCount)
		{
			return;
		}
		HUD_WeaponSelect_SlotContainer componentInChildren = this._slotParent.GetChild(index).GetComponentInChildren<HUD_WeaponSelect_SlotContainer>();
		this.SelectWeaponType(componentInChildren.heldSlots.First<HUD_WeaponSelect_Slot>().weapon.weaponType.value);
	}

	// Token: 0x06000462 RID: 1122 RVA: 0x00015254 File Offset: 0x00013454
	private void SelectWeaponType(string selectedWeaponType)
	{
		this.Log("Selecting weapon type: " + selectedWeaponType, "SelectWeaponType");
		StringRef weaponType = this._currentWeapon.value.weaponType;
		if (weaponType.value != selectedWeaponType)
		{
			this.Log(string.Concat(new string[] { "Type changed from ", weaponType.value, " to ", selectedWeaponType, ". Resetting slot index." }), "SelectWeaponType");
			this._currentSlotIndex = 0;
		}
		else
		{
			HUD_WeaponSelect_SlotContainer hud_WeaponSelect_SlotContainer = this._slotContainersByWeaponType[weaponType.value];
			int currentSlotIndex = this._currentSlotIndex;
			this._currentSlotIndex = (this._currentSlotIndex + 1) % hud_WeaponSelect_SlotContainer.heldSlots.Count;
			if (currentSlotIndex != this._currentSlotIndex)
			{
				this.Log(string.Format("Current slot index set to {0} for weapon type {1}.", this._currentSlotIndex, weaponType.value), "SelectWeaponType");
			}
			else
			{
				this.Log(string.Format("Current slot index remains {0} for weapon type {1}.", this._currentSlotIndex, weaponType.value), "SelectWeaponType");
			}
		}
		this.SelectSlotIndexOfType(this._currentSlotIndex, selectedWeaponType);
	}

	// Token: 0x06000463 RID: 1123 RVA: 0x00015374 File Offset: 0x00013574
	private void SelectSlotIndexOfType(int index, string weaponType)
	{
		Weapon weapon = this._slotContainersByWeaponType[weaponType].heldSlots[index].weapon;
		if (this._currentWeapon.value == weapon)
		{
			this.Log("Weapon " + weapon.name + " is already equipped. Aborting selection.", "SelectSlotIndexOfType");
			return;
		}
		int num = this._weapons.IndexOf(weapon);
		this.Log(string.Format("Selecting weapon slot index {0} for weapon type {1} with weapon: {2} (Index in weapons list: {3})", new object[] { index, weaponType, weapon.name, num }), "SelectSlotIndexOfType");
		Event<int> onWeaponSelectRequested = this._OnWeaponSelectRequested;
		if (onWeaponSelectRequested == null)
		{
			return;
		}
		onWeaponSelectRequested.Invoke(num);
	}

	// Token: 0x06000464 RID: 1124 RVA: 0x0001542C File Offset: 0x0001362C
	private void CreateNewWeaponHUDSlot(Weapon weapon)
	{
		this.Log(string.Concat(new string[]
		{
			"Weapon added: ",
			weapon.name,
			" (",
			weapon.weaponType.value,
			")"
		}), "CreateNewWeaponHUDSlot");
		HUD_WeaponSelect_SlotContainer componentInChildren;
		if (!this._slotContainersByWeaponType.TryGetValue(weapon.weaponType.value, out componentInChildren))
		{
			this.Log("Creating new slot container for weapon type: " + weapon.weaponType.value, "CreateNewWeaponHUDSlot");
			GameObject gameObject = Object.Instantiate<GameObject>(this._weaponSlotContainerPrefab, this._slotParent);
			gameObject.name = "Slots_" + weapon.weaponType.value;
			componentInChildren = gameObject.GetComponentInChildren<HUD_WeaponSelect_SlotContainer>();
			this._slotContainersByWeaponType.Add(weapon.weaponType.value, componentInChildren);
		}
		GameObject gameObject2 = Object.Instantiate<GameObject>(this._weaponSlotPrefab, componentInChildren.transform);
		gameObject2.name = "Slot_" + weapon.name;
		gameObject2.transform.localPosition = Vector3.zero;
		HUD_WeaponSelect_Slot componentInChildren2 = gameObject2.GetComponentInChildren<HUD_WeaponSelect_Slot>();
		componentInChildren2.Initialize(weapon);
		componentInChildren.heldSlots.Add(componentInChildren2);
		this.SortSlots(componentInChildren);
		List<KeyValuePair<string, HUD_WeaponSelect_SlotContainer>> list = this._slotContainersByWeaponType.OrderBy<KeyValuePair<string, HUD_WeaponSelect_SlotContainer>, int>((KeyValuePair<string, HUD_WeaponSelect_SlotContainer> kvp) => this._weaponTypeOrder.IndexOf(this._weaponTypeOrder.FirstOrDefault<StringSO>((StringSO x) => x.value == kvp.Key))).ToList<KeyValuePair<string, HUD_WeaponSelect_SlotContainer>>();
		int num = 0;
		foreach (KeyValuePair<string, HUD_WeaponSelect_SlotContainer> keyValuePair in list)
		{
			keyValuePair.Value.transform.SetAsLastSibling();
			keyValuePair.Value.SetIconFromIndex(num);
			num++;
		}
	}

	// Token: 0x06000465 RID: 1125 RVA: 0x000155D4 File Offset: 0x000137D4
	private int GetSlotOrder(Weapon weapon)
	{
		int num = this._weaponSlotOrder.IndexOf(weapon.Entity().id);
		if (num >= 0)
		{
			return num;
		}
		return int.MaxValue;
	}

	// Token: 0x06000466 RID: 1126 RVA: 0x00015604 File Offset: 0x00013804
	private void SortSlots(HUD_WeaponSelect_SlotContainer container)
	{
		List<HUD_WeaponSelect_Slot> list = container.heldSlots.OrderBy<HUD_WeaponSelect_Slot, int>((HUD_WeaponSelect_Slot slot) => this.GetSlotOrder(slot.weapon)).ToList<HUD_WeaponSelect_Slot>();
		container.heldSlots.Clear();
		container.heldSlots.AddRange(list);
		for (int i = 0; i < list.Count; i++)
		{
			list[i].transform.SetSiblingIndex(i + 1);
		}
	}

	// Token: 0x06000467 RID: 1127 RVA: 0x0001566C File Offset: 0x0001386C
	private void MarkWeaponSlotAsEquiped(Weapon weapon)
	{
		if (weapon == null)
		{
			return;
		}
		this.Log(string.Concat(new string[]
		{
			"Weapon equipped: ",
			weapon.name,
			" (",
			weapon.weaponType.value,
			")"
		}), "MarkWeaponSlotAsEquiped");
		List<HUD_WeaponSelect_Slot> list = this._slotContainersByWeaponType.Values.SelectMany<HUD_WeaponSelect_SlotContainer, HUD_WeaponSelect_Slot>((HUD_WeaponSelect_SlotContainer x) => x.heldSlots).ToList<HUD_WeaponSelect_Slot>();
		list.ForEach(delegate(HUD_WeaponSelect_Slot x)
		{
			x.SetIsEquipped(false);
		});
		HUD_WeaponSelect_Slot hud_WeaponSelect_Slot = list.FirstOrDefault<HUD_WeaponSelect_Slot>((HUD_WeaponSelect_Slot x) => x.weapon == weapon);
		if (hud_WeaponSelect_Slot == null)
		{
			Debug.LogError("No slot found for equipped weapon: " + weapon.name + ". This should not happen!", base.gameObject);
			return;
		}
		hud_WeaponSelect_Slot.SetIsEquipped(true);
	}

	// Token: 0x06000468 RID: 1128 RVA: 0x00015788 File Offset: 0x00013988
	private void ShowForDuration(Weapon _)
	{
		Timing.RunCoroutineSingleton(this._DoShowForDuration().CancelWith(base.gameObject), this.GetHashCode().ToString() + "_DoShowForDuration", SingletonBehavior.Overwrite);
	}

	// Token: 0x06000469 RID: 1129 RVA: 0x000157C5 File Offset: 0x000139C5
	private IEnumerator<float> _DoShowForDuration()
	{
		CanvasGroup canvasGroup = this._canvas.GetComponent<CanvasGroup>();
		this._fadeTween.Kill(false);
		this._canvas.enabled = true;
		canvasGroup.alpha = 1f;
		yield return Timing.WaitForSeconds(this._showDuration);
		this._fadeTween = canvasGroup.DOFade(0f, this._fadeDuration).OnKill(delegate
		{
			this._canvas.enabled = false;
		});
		yield break;
	}

	// Token: 0x040003A6 RID: 934
	[SerializeField]
	private Transform _slotParent;

	// Token: 0x040003A7 RID: 935
	[SerializeField]
	private ReferenceSO<Weapon> _currentWeapon;

	// Token: 0x040003A8 RID: 936
	[SerializeField]
	private RuntimeListSO<Weapon> _weapons;

	// Token: 0x040003A9 RID: 937
	[SerializeField]
	private InputSO _input;

	// Token: 0x040003AA RID: 938
	[SerializeField]
	private GameObject _weaponSlotPrefab;

	// Token: 0x040003AB RID: 939
	[SerializeField]
	private GameObject _weaponSlotContainerPrefab;

	// Token: 0x040003AC RID: 940
	[SerializeField]
	private Event<int> _OnWeaponSelectRequested;

	// Token: 0x040003AD RID: 941
	[SerializeField]
	private Canvas _canvas;

	// Token: 0x040003AE RID: 942
	[SerializeField]
	private float _showDuration = 3f;

	// Token: 0x040003AF RID: 943
	[SerializeField]
	private float _fadeDuration = 0.5f;

	// Token: 0x040003B0 RID: 944
	[SerializeField]
	private List<StringSO> _weaponTypeOrder;

	// Token: 0x040003B1 RID: 945
	[SerializeField]
	private List<StringSO> _weaponSlotOrder;

	// Token: 0x040003B2 RID: 946
	[SerializeField]
	private List<BoolRef> _blockers;

	// Token: 0x040003B4 RID: 948
	private Dictionary<string, HUD_WeaponSelect_SlotContainer> _slotContainersByWeaponType = new Dictionary<string, HUD_WeaponSelect_SlotContainer>();

	// Token: 0x040003B5 RID: 949
	private int _currentSlotIndex;

	// Token: 0x040003B6 RID: 950
	private Tween _fadeTween;
}
