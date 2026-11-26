using System;
using System.Collections.Generic;
using System.Linq;
using MEC;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000EC RID: 236
[DefaultExecutionOrder(-1000000)]
public class SaveManager : MonoBehaviour, ILoggable
{
	// Token: 0x17000113 RID: 275
	// (get) Token: 0x060006AA RID: 1706 RVA: 0x0001D71C File Offset: 0x0001B91C
	// (set) Token: 0x060006AB RID: 1707 RVA: 0x0001D724 File Offset: 0x0001B924
	public bool debugMessages { get; private set; }

	// Token: 0x17000114 RID: 276
	// (get) Token: 0x060006AC RID: 1708 RVA: 0x0001D730 File Offset: 0x0001B930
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

	// Token: 0x060006AD RID: 1709 RVA: 0x0001D768 File Offset: 0x0001B968
	private void OnEnable()
	{
		this._ownedEquipables.OnChange_Register(new Action<ListSO<Equipable>>(this.Dirty));
		this._equipedEquippables.OnChange_Register(new Action<ListSO<EquipableSelection>>(this.Dirty));
		foreach (ListSO<EquipableSelection> listSO in this._outfits)
		{
			listSO.OnChange_Register(new Action<ListSO<EquipableSelection>>(this.Dirty));
		}
		if (!this._alreadyLoadedThisSession.value)
		{
			this._alreadyLoadedThisSession.value = true;
			Timing.CallDelayed(0f, new Action(this.Load));
		}
	}

	// Token: 0x060006AE RID: 1710 RVA: 0x0001D824 File Offset: 0x0001BA24
	private void OnDisable()
	{
		this._ownedEquipables.OnChange_Unregister(new Action<ListSO<Equipable>>(this.Dirty));
		this._equipedEquippables.OnChange_Unregister(new Action<ListSO<EquipableSelection>>(this.Dirty));
		foreach (ListSO<EquipableSelection> listSO in this._outfits)
		{
			listSO.OnChange_Unregister(new Action<ListSO<EquipableSelection>>(this.Dirty));
		}
	}

	// Token: 0x060006AF RID: 1711 RVA: 0x0001D8B0 File Offset: 0x0001BAB0
	private void LateUpdate()
	{
		if (!this._dirtied)
		{
			return;
		}
		this.Save();
		this._dirtied = false;
	}

	// Token: 0x060006B0 RID: 1712 RVA: 0x0001D8C8 File Offset: 0x0001BAC8
	public void Load()
	{
		this.Log("Loading owned equipables", "Load");
		this._ownedEquipables.Clear();
		foreach (Equipable equipable in this.AllEquipables)
		{
			if (this._save.GetInt(equipable.name + "_owned", 0) == 1)
			{
				this.Log("Loading " + equipable.name + " as owned", "Load");
				this._ownedEquipables.Add(equipable);
			}
		}
		this.Log("Loading equipped equipables", "Load");
		this._equipedEquippables.Clear();
		foreach (Equipable equipable2 in this.AllEquipables)
		{
			if (this._save.GetInt(equipable2.name + "_equipped", 0) == 1)
			{
				this.Log("Loading " + equipable2.name + " as equipped", "Load");
				this._equipedEquippables.Add(this.LoadEquipableSelection(equipable2, equipable2.layer.name));
			}
		}
		this.Log("Loading outfits", "Load");
		for (int i = 0; i < this._outfits.Count; i++)
		{
			this._outfits[i].Clear();
		}
		foreach (Equipable equipable3 in this.AllEquipables)
		{
			for (int j = 0; j < this._outfits.Count; j++)
			{
				if (this._save.GetString(string.Format("{0}_outfit_{1}", equipable3.layer.name, j), "") == equipable3.name)
				{
					this._outfits[j].Add(this.LoadEquipableSelection(equipable3, string.Format("{0}_outfit_{1}", equipable3.layer.name, j)));
				}
			}
		}
		string @string = this._save.GetString("Scene", string.Empty);
		if (!string.IsNullOrEmpty(@string))
		{
			this._savedScene.SetSceneName(@string);
		}
		this.Log("Loaded scene: " + this._savedScene.sceneName + " from save data.", "Load");
	}

	// Token: 0x060006B1 RID: 1713 RVA: 0x0001DB78 File Offset: 0x0001BD78
	private void Save()
	{
		this.Log(string.Format("Saving {0} owned equipables", this._ownedEquipables.Count), "Save");
		foreach (Equipable equipable3 in this._ownedEquipables)
		{
			this.Log("Saving " + equipable3.name + " as owned", "Save");
			this._save.SetInt(equipable3.name + "_owned", 1);
		}
		foreach (Equipable equipable2 in this.AllEquipables)
		{
			for (int i = 0; i < this._outfits.Count; i++)
			{
				this._save.DeleteKey(string.Format("{0}_outfit_{1}", equipable2.layer.name, i));
				this._save.DeleteKey(string.Format("{0}_outfit_{1}_color", equipable2.layer.name, i));
				this._save.DeleteKey(string.Format("{0}_outfit_{1}_texture", equipable2.layer.name, i));
				this._save.DeleteKey(string.Format("{0}_outfit_{1}_type", equipable2.layer.name, i));
				this._save.DeleteKey(string.Format("{0}_outfit_{1}_customcolor", equipable2.layer.name, i));
				this._save.DeleteKey(string.Format("{0}_outfit_{1}_color_r", equipable2.layer.name, i));
				this._save.DeleteKey(string.Format("{0}_outfit_{1}_color_g", equipable2.layer.name, i));
				this._save.DeleteKey(string.Format("{0}_outfit_{1}_color_b", equipable2.layer.name, i));
			}
			this._save.DeleteKey(equipable2.name + "_equipped");
			this._save.DeleteKey(equipable2.layer.name + "_color");
			this._save.DeleteKey(equipable2.layer.name + "_texture");
			this._save.DeleteKey(equipable2.layer.name + "_type");
			this._save.DeleteKey(equipable2.layer.name + "_customcolor");
			this._save.DeleteKey(equipable2.layer.name + "_color_r");
			this._save.DeleteKey(equipable2.layer.name + "_color_g");
			this._save.DeleteKey(equipable2.layer.name + "_color_b");
		}
		this.Log(string.Format("Saving {0} equipped equipables", this._equipedEquippables.Count), "Save");
		using (IEnumerator<Equipable> enumerator = this.AllEquipables.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Equipable equipable = enumerator.Current;
				EquipableSelection equipableSelection = this._equipedEquippables.FirstOrDefault<EquipableSelection>((EquipableSelection x) => x.equipable == equipable);
				if (equipableSelection != null)
				{
					this.Log("Saving " + equipable.name + " as equipped", "Save");
					this._save.SetInt(equipableSelection.equipable.name + "_equipped", 1);
					this._save.SetInt(equipableSelection.equipable.layer.name + "_color", equipableSelection.colorVariant);
					this._save.SetInt(equipableSelection.equipable.layer.name + "_texture", equipableSelection.textureVariant);
					this._save.SetInt(equipableSelection.equipable.layer.name + "_type", equipableSelection.typeVariant);
					this.SaveCustomColor(equipableSelection.equipable.layer.name, equipableSelection);
				}
			}
		}
		for (int j = 0; j < this._outfits.Count; j++)
		{
			foreach (EquipableSelection equipableSelection2 in this._outfits[j])
			{
				this._save.SetString(string.Format("{0}_outfit_{1}", equipableSelection2.equipable.layer.name, j), equipableSelection2.equipable.name);
				this._save.SetInt(string.Format("{0}_outfit_{1}_color", equipableSelection2.equipable.layer.name, j), equipableSelection2.colorVariant);
				this._save.SetInt(string.Format("{0}_outfit_{1}_texture", equipableSelection2.equipable.layer.name, j), equipableSelection2.textureVariant);
				this._save.SetInt(string.Format("{0}_outfit_{1}_type", equipableSelection2.equipable.layer.name, j), equipableSelection2.typeVariant);
				this.SaveCustomColor(string.Format("{0}_outfit_{1}", equipableSelection2.equipable.layer.name, j), equipableSelection2);
			}
		}
	}

	// Token: 0x060006B2 RID: 1714 RVA: 0x0001E1B0 File Offset: 0x0001C3B0
	private EquipableSelection LoadEquipableSelection(Equipable equipable, string keyPrefix)
	{
		int @int = this._save.GetInt(keyPrefix + "_color", 0);
		int int2 = this._save.GetInt(keyPrefix + "_texture", 0);
		int int3 = this._save.GetInt(keyPrefix + "_type", 0);
		bool @bool = this._save.GetBool(keyPrefix + "_customcolor", false);
		Color color = new Color(this._save.GetFloat(keyPrefix + "_color_r", 1f), this._save.GetFloat(keyPrefix + "_color_g", 1f), this._save.GetFloat(keyPrefix + "_color_b", 1f), 1f);
		return new EquipableSelection(equipable, int3, int2, @int, @bool, color);
	}

	// Token: 0x060006B3 RID: 1715 RVA: 0x0001E288 File Offset: 0x0001C488
	private void SaveCustomColor(string keyPrefix, EquipableSelection selection)
	{
		this._save.SetBool(keyPrefix + "_customcolor", selection.useCustomColor);
		this._save.SetFloat(keyPrefix + "_color_r", selection.customColor.r);
		this._save.SetFloat(keyPrefix + "_color_g", selection.customColor.g);
		this._save.SetFloat(keyPrefix + "_color_b", selection.customColor.b);
	}

	// Token: 0x060006B4 RID: 1716 RVA: 0x0001E314 File Offset: 0x0001C514
	private void Dirty(ListSO<EquipableSelection> _)
	{
		this.Dirty();
	}

	// Token: 0x060006B5 RID: 1717 RVA: 0x0001E31C File Offset: 0x0001C51C
	private void Dirty(ListSO<Equipable> _)
	{
		this.Dirty();
	}

	// Token: 0x060006B6 RID: 1718 RVA: 0x0001E324 File Offset: 0x0001C524
	public void Dirty()
	{
		this._dirtied = true;
	}

	// Token: 0x040005A6 RID: 1446
	[SerializeField]
	private ListSO<Equipable> _ownedEquipables;

	// Token: 0x040005A7 RID: 1447
	[SerializeField]
	private ListSO<EquipableSelection> _equipedEquippables;

	// Token: 0x040005A8 RID: 1448
	[SerializeField]
	private ListSO<Equipable> _allEquipables;

	// Token: 0x040005A9 RID: 1449
	[SerializeField]
	private ListSO<Equipable> _customEquipables;

	// Token: 0x040005AA RID: 1450
	[SerializeField]
	private List<ListSO<EquipableSelection>> _outfits;

	// Token: 0x040005AB RID: 1451
	[SerializeField]
	private BoolSO _alreadyLoadedThisSession;

	// Token: 0x040005AC RID: 1452
	[SerializeField]
	private SceneSO _savedScene;

	// Token: 0x040005AD RID: 1453
	[SerializeField]
	private SaveSO _save;

	// Token: 0x040005AF RID: 1455
	private bool _dirtied;
}
