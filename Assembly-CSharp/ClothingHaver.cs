using System;
using System.Collections.Generic;
using System.Linq;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200002F RID: 47
public class ClothingHaver : MonoBehaviour, ILoggable
{
	// Token: 0x1700001E RID: 30
	// (get) Token: 0x06000115 RID: 277 RVA: 0x00006C84 File Offset: 0x00004E84
	// (set) Token: 0x06000116 RID: 278 RVA: 0x00006C8C File Offset: 0x00004E8C
	public bool debugMessages { get; private set; }

	// Token: 0x06000117 RID: 279 RVA: 0x00006C95 File Offset: 0x00004E95
	private void OnEnable()
	{
		this.UpdateCurrentPlayerClothing();
		this._playerEquippedEquipables.OnChange_Register(new Action<ListSO<EquipableSelection>>(this.DirtyCurrentPlayerClothing));
	}

	// Token: 0x06000118 RID: 280 RVA: 0x00006CB4 File Offset: 0x00004EB4
	private void OnDisable()
	{
		this._playerEquippedEquipables.OnChange_Unregister(new Action<ListSO<EquipableSelection>>(this.DirtyCurrentPlayerClothing));
	}

	// Token: 0x06000119 RID: 281 RVA: 0x00006CCD File Offset: 0x00004ECD
	private void LateUpdate()
	{
		if (this._dirty)
		{
			this._dirty = false;
			this.UpdateCurrentPlayerClothing();
		}
	}

	// Token: 0x0600011A RID: 282 RVA: 0x00006CE4 File Offset: 0x00004EE4
	private void DirtyCurrentPlayerClothing(ListSO<EquipableSelection> _)
	{
		this.DirtyCurrentPlayerClothing();
	}

	// Token: 0x0600011B RID: 283 RVA: 0x00006CEC File Offset: 0x00004EEC
	public void DirtyCurrentPlayerClothing()
	{
		this.Log("", "DirtyCurrentPlayerClothing");
		this._dirty = true;
	}

	// Token: 0x0600011C RID: 284 RVA: 0x00006D05 File Offset: 0x00004F05
	private void UpdateCurrentPlayerClothing(ListSO<EquipableSelection> _)
	{
		this.UpdateCurrentPlayerClothing();
	}

	// Token: 0x0600011D RID: 285 RVA: 0x00006D10 File Offset: 0x00004F10
	private void UpdateCurrentPlayerClothing()
	{
		this.Log("", "UpdateCurrentPlayerClothing");
		this._currentPlayerClothing.Clear();
		foreach (EquipableSelection equipableSelection in this._playerEquippedEquipables)
		{
			EquipablePart equipablePart = equipableSelection.equipable as EquipablePart;
			if (equipablePart != null)
			{
				this.EquipClothing(equipablePart, equipableSelection.typeVariant, equipableSelection.textureVariant);
				this.Log("Equipped " + equipablePart.name, "UpdateCurrentPlayerClothing");
			}
		}
		int count = this._currentPlayerClothing.Count;
		List<Equipable> equipables = this._playerEquippedEquipables.Select<EquipableSelection, Equipable>((EquipableSelection x) => x.equipable).ToList<Equipable>();
		foreach (ClothingPiece clothingPiece in this._currentPlayerClothing.Where<ClothingPiece>((ClothingPiece clothing) => !equipables.Contains(clothing.so)).ToList<ClothingPiece>())
		{
			this._currentPlayerClothing.Remove(clothingPiece);
			this.Log(string.Format("Removed {0} from {1} slot", clothingPiece.so.name, clothingPiece.so.partLayer), "UpdateCurrentPlayerClothing");
		}
		if (count != this._currentPlayerClothing.Count)
		{
			this._OnClothingChange.Invoke();
		}
	}

	// Token: 0x0600011E RID: 286 RVA: 0x00006EA0 File Offset: 0x000050A0
	public void EquipClothing(EquipablePart equippedPart)
	{
		this.EquipClothing(equippedPart, 0, 0);
	}

	// Token: 0x0600011F RID: 287 RVA: 0x00006EAC File Offset: 0x000050AC
	public void EquipClothing(EquipablePart equippedPart, int typeVariant, int colorVariant)
	{
		ClothingPiece clothingPiece = this._currentPlayerClothing.FirstOrDefault<ClothingPiece>((ClothingPiece x) => x.so.partLayer == equippedPart.partLayer);
		if (clothingPiece != null)
		{
			this._currentPlayerClothing.Remove(clothingPiece);
			this.Log(string.Format("Removed {0} from {1} slot", clothingPiece.so.name, clothingPiece.so.partLayer), "EquipClothing");
		}
		ClothingPiece clothingPiece2 = new ClothingPiece(equippedPart, typeVariant, colorVariant);
		this._currentPlayerClothing.Add(clothingPiece2);
		this.Log(string.Format("Added {0} to {1} slot", clothingPiece2.so.name, clothingPiece2.so.partLayer), "EquipClothing");
		this._allClothingIsUndamaged.value = this._currentPlayerClothing.All<ClothingPiece>((ClothingPiece x) => !x.isDamaged);
		Event<Void> onClothingChange = this._OnClothingChange;
		if (onClothingChange != null)
		{
			onClothingChange.Invoke();
		}
		this.CalculateClothingPercentage();
	}

	// Token: 0x06000120 RID: 288 RVA: 0x00006FAC File Offset: 0x000051AC
	public void DamageClothingFromGrab()
	{
		int num = (DifficultyManager.IsHard ? DifficultyManager.Tuning.clothingApplications : 1);
		for (int i = 0; i < num; i++)
		{
			this.DamageRandomClothing();
		}
	}

	// Token: 0x06000121 RID: 289 RVA: 0x00006FE0 File Offset: 0x000051E0
	public void DamageRandomClothing()
	{
		if (this._currentPlayerClothing.Count <= 0)
		{
			this.Log("Player has no clothing, skipping damage", "DamageRandomClothing");
			return;
		}
		List<ClothingPiece> list = this._currentPlayerClothing.Where<ClothingPiece>((ClothingPiece x) => (!this._ignoreDamageArmsInner.value || !(x.so.partLayer.value == "Arms Inner")) && (!this._ignoreDamageArmsOuter.value || !(x.so.partLayer.value == "Arms Outer")) && (!this._ignoreDamageBodysuit.value || !(x.so.partLayer.value == "Body Suit")) && (!this._ignoreDamageBottomInner.value || !(x.so.partLayer.value == "Bot Inner")) && (!this._ignoreDamageBottomOuter.value || !(x.so.partLayer.value == "Bot Outer")) && (!this._ignoreDamageLegsInner.value || !(x.so.partLayer.value == "Legs Inner")) && (!this._ignoreDamageLegsOuter.value || !(x.so.partLayer.value == "Legs Outer")) && (!this._ignoreDamageTopInner.value || !(x.so.partLayer.value == "Top Inner")) && (!this._ignoreDamageTopOuter.value || !(x.so.partLayer.value == "Top Outer")) && !x.isBroken && x.isBreakable).ToList<ClothingPiece>();
		if (list.Any<ClothingPiece>())
		{
			ClothingPiece random = list.GetRandom<ClothingPiece>();
			random.ChangeDurability(-1);
			this.Log(string.Format("Damaged {0} in {1} slot", random.so.name, random.so.partLayer), "DamageRandomClothing");
			Event<Void> onClothingDamage = this._OnClothingDamage;
			if (onClothingDamage != null)
			{
				onClothingDamage.Invoke();
			}
			if (random.isBroken)
			{
				Event<Void> onClothingBreak = this._OnClothingBreak;
				if (onClothingBreak != null)
				{
					onClothingBreak.Invoke();
				}
				this.Log(random.so.name + " broke!", "DamageRandomClothing");
			}
			this._allClothingIsUndamaged.value = this._currentPlayerClothing.All<ClothingPiece>((ClothingPiece x) => !x.isDamaged);
			Event<Void> onClothingChange = this._OnClothingChange;
			if (onClothingChange != null)
			{
				onClothingChange.Invoke();
			}
			this.CalculateClothingPercentage();
			return;
		}
		this.Log("Player has no undamaged breakable clothing, skipping damage", "DamageRandomClothing");
	}

	// Token: 0x06000122 RID: 290 RVA: 0x00007118 File Offset: 0x00005318
	public void CycleClothingDurabilityOnLayer(StringSO layer)
	{
		ClothingPiece clothingPiece = this._currentPlayerClothing.FirstOrDefault<ClothingPiece>((ClothingPiece x) => x.so.partLayer == layer);
		if (clothingPiece == null)
		{
			this.Log(string.Format("Player has no clothing on {0}, skipping damage", layer), "CycleClothingDurabilityOnLayer");
			return;
		}
		if (clothingPiece.currentDurability <= 0)
		{
			clothingPiece.RestoreDurability();
			this.Log(string.Format("Restored {0} in {1} slot", clothingPiece.so.name, clothingPiece.so.partLayer), "CycleClothingDurabilityOnLayer");
			Event<Void> onClothingRepair = this._OnClothingRepair;
			if (onClothingRepair != null)
			{
				onClothingRepair.Invoke();
			}
		}
		else
		{
			clothingPiece.ChangeDurability(-1);
			this.Log(string.Format("Damaged {0} in {1} slot", clothingPiece.so.name, clothingPiece.so.partLayer), "CycleClothingDurabilityOnLayer");
			Event<Void> onClothingDamage = this._OnClothingDamage;
			if (onClothingDamage != null)
			{
				onClothingDamage.Invoke();
			}
			if (clothingPiece.isBroken)
			{
				Event<Void> onClothingBreak = this._OnClothingBreak;
				if (onClothingBreak != null)
				{
					onClothingBreak.Invoke();
				}
				this.Log(clothingPiece.so.name + " broke!", "CycleClothingDurabilityOnLayer");
			}
		}
		this._allClothingIsUndamaged.value = this._currentPlayerClothing.All<ClothingPiece>((ClothingPiece x) => !x.isDamaged);
		Event<Void> onClothingChange = this._OnClothingChange;
		if (onClothingChange != null)
		{
			onClothingChange.Invoke();
		}
		this.CalculateClothingPercentage();
	}

	// Token: 0x06000123 RID: 291 RVA: 0x00007284 File Offset: 0x00005484
	private void CalculateClothingPercentage()
	{
		IEnumerable<ClothingPiece> enumerable = this._currentPlayerClothing.Where<ClothingPiece>((ClothingPiece x) => x.isBreakable);
		float num = (float)enumerable.Sum<ClothingPiece>((ClothingPiece x) => x.so.stateCount);
		float num2 = (float)enumerable.Sum<ClothingPiece>((ClothingPiece x) => x.currentDurability);
		if (num == 0f)
		{
			num = 1f;
		}
		this._clothingPercentage.value = num2 / num;
		this.Log(string.Format("Clothing Percentage: {0} / {1} = {2}", num2, num, this._clothingPercentage.value), "CalculateClothingPercentage");
	}

	// Token: 0x06000124 RID: 292 RVA: 0x00007358 File Offset: 0x00005558
	public void RepairAllClothing()
	{
		IEnumerable<ClothingPiece> enumerable = this._currentPlayerClothing.Where<ClothingPiece>((ClothingPiece x) => x.isBreakable);
		foreach (ClothingPiece clothingPiece in enumerable)
		{
			clothingPiece.ChangeDurability(clothingPiece.so.stateCount - clothingPiece.currentDurability);
		}
		this.CalculateClothingPercentage();
		bool flag = !this._allClothingIsUndamaged.value;
		this._allClothingIsUndamaged.value = enumerable.All<ClothingPiece>((ClothingPiece x) => !x.isDamaged);
		if (flag)
		{
			Event<Void> onClothingChange = this._OnClothingChange;
			if (onClothingChange != null)
			{
				onClothingChange.Invoke();
			}
			Event<Void> onClothingRepair = this._OnClothingRepair;
			if (onClothingRepair != null)
			{
				onClothingRepair.Invoke();
			}
		}
		this.Log("Repaired all clothing", "RepairAllClothing");
	}

	// Token: 0x0400014A RID: 330
	[SerializeField]
	private ListSO<EquipableSelection> _playerEquippedEquipables;

	// Token: 0x0400014B RID: 331
	[SerializeField]
	private RuntimeListSO<ClothingPiece> _currentPlayerClothing;

	// Token: 0x0400014C RID: 332
	[SerializeField]
	private FloatSO _clothingPercentage;

	// Token: 0x0400014D RID: 333
	[SerializeField]
	private BoolRef _allClothingIsUndamaged;

	// Token: 0x0400014E RID: 334
	[SerializeField]
	private Event<Void> _OnClothingChange;

	// Token: 0x0400014F RID: 335
	[SerializeField]
	private Event<Void> _OnClothingDamage;

	// Token: 0x04000150 RID: 336
	[SerializeField]
	private Event<Void> _OnClothingBreak;

	// Token: 0x04000151 RID: 337
	[SerializeField]
	private Event<Void> _OnClothingRepair;

	// Token: 0x04000152 RID: 338
	[SerializeField]
	private BoolSO _ignoreDamageArmsInner;

	// Token: 0x04000153 RID: 339
	[SerializeField]
	private BoolSO _ignoreDamageArmsOuter;

	// Token: 0x04000154 RID: 340
	[SerializeField]
	private BoolSO _ignoreDamageBodysuit;

	// Token: 0x04000155 RID: 341
	[SerializeField]
	private BoolSO _ignoreDamageBottomInner;

	// Token: 0x04000156 RID: 342
	[SerializeField]
	private BoolSO _ignoreDamageBottomOuter;

	// Token: 0x04000157 RID: 343
	[SerializeField]
	private BoolSO _ignoreDamageLegsInner;

	// Token: 0x04000158 RID: 344
	[SerializeField]
	private BoolSO _ignoreDamageLegsOuter;

	// Token: 0x04000159 RID: 345
	[SerializeField]
	private BoolSO _ignoreDamageTopInner;

	// Token: 0x0400015A RID: 346
	[SerializeField]
	private BoolSO _ignoreDamageTopOuter;

	// Token: 0x0400015C RID: 348
	private bool _dirty;
}
