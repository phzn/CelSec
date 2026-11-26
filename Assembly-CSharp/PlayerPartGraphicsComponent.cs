using System;
using System.Collections.Generic;
using System.Linq;
using MEC;
using QuickLog;
using Sirenix.OdinInspector;
using Spine;
using Spine.Unity;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000CF RID: 207
[DefaultExecutionOrder(-100)]
public class PlayerPartGraphicsComponent : SerializedMonoBehaviour, ILoggable
{
	// Token: 0x170000F6 RID: 246
	// (get) Token: 0x06000600 RID: 1536 RVA: 0x0001AAAA File Offset: 0x00018CAA
	// (set) Token: 0x06000601 RID: 1537 RVA: 0x0001AAB2 File Offset: 0x00018CB2
	public bool debugMessages { get; private set; }

	// Token: 0x06000602 RID: 1538 RVA: 0x0001AABB File Offset: 0x00018CBB
	private void OnEnable()
	{
		this.CreateAndSetCombinedSkin(this._currentPlayerClothing);
		this._currentPlayerClothing.OnChange_Register(new Action<ListSO<ClothingPiece>>(this.CreateAndSetCombinedSkin));
		this._skinsToUse.OnChange_Register(new Action<ListSO<StringSO>>(this.CreateAndSetCombinedSkin));
	}

	// Token: 0x06000603 RID: 1539 RVA: 0x0001AAF7 File Offset: 0x00018CF7
	private void OnDisable()
	{
		this._currentPlayerClothing.OnChange_Unregister(new Action<ListSO<ClothingPiece>>(this.CreateAndSetCombinedSkin));
		this._skinsToUse.OnChange_Unregister(new Action<ListSO<StringSO>>(this.CreateAndSetCombinedSkin));
	}

	// Token: 0x06000604 RID: 1540 RVA: 0x0001AB27 File Offset: 0x00018D27
	private void CreateAndSetCombinedSkin(ListSO<StringSO> _)
	{
		this._shouldUpdateAtEndOfFrame = true;
	}

	// Token: 0x06000605 RID: 1541 RVA: 0x0001AB30 File Offset: 0x00018D30
	private void CreateAndSetCombinedSkin(ListSO<ClothingPiece> _)
	{
		this._shouldUpdateAtEndOfFrame = true;
	}

	// Token: 0x06000606 RID: 1542 RVA: 0x0001AB39 File Offset: 0x00018D39
	private void LateUpdate()
	{
		if (!this._shouldUpdateAtEndOfFrame)
		{
			return;
		}
		this._shouldUpdateAtEndOfFrame = false;
		this.CreateAndSetCombinedSkin();
	}

	// Token: 0x06000607 RID: 1543 RVA: 0x0001AB54 File Offset: 0x00018D54
	public void CreateAndSetCombinedSkin()
	{
		this.Log("", "CreateAndSetCombinedSkin");
		List<StringSO> setLayers = new List<StringSO>();
		if (this.combinedSkin == null)
		{
			this.combinedSkin = new Skin("combinedSkin");
		}
		this.combinedSkin.Clear();
		foreach (ClothingPiece clothingPiece in this._currentPlayerClothing)
		{
			if (clothingPiece.isBroken)
			{
				this.Log("Clothing piece " + clothingPiece.so.name + " is broken, skipping", "CreateAndSetCombinedSkin");
			}
			else
			{
				int num = (clothingPiece.so.isBreakable ? (clothingPiece.so.stateCount - clothingPiece.currentDurability) : 0);
				int typeVariant = clothingPiece.typeVariant;
				int colorVariant = clothingPiece.colorVariant;
				if (typeVariant >= clothingPiece.so.typeVariants.Count)
				{
					throw new Exception(string.Format("Type variant index {0} is out of range for clothing piece {1}", typeVariant, clothingPiece.so.name));
				}
				EquipablePartTypeVariant equipablePartTypeVariant = clothingPiece.so.typeVariants[typeVariant];
				if (colorVariant >= equipablePartTypeVariant.textureVariants.Count)
				{
					throw new Exception(string.Format("Color variant index {0} is out of range for clothing piece {1}", colorVariant, clothingPiece.so.name));
				}
				EquipablePartTextureVariant equipablePartTextureVariant = equipablePartTypeVariant.textureVariants[colorVariant];
				if (num >= equipablePartTextureVariant.partNames.Count)
				{
					throw new Exception(string.Format("Part index {0} is out of range for clothing piece {1}", num, clothingPiece.so.name));
				}
				StringSO stringSO = equipablePartTextureVariant.partNames[num];
				this.Log("Clothing piece " + clothingPiece.so.name + " is using part " + stringSO.value, "CreateAndSetCombinedSkin");
				Skin skin = this._skeletonMecanim.Skeleton.Data.FindSkin(stringSO.value);
				if (skin == null)
				{
					throw new Exception("Cannot find skin '" + stringSO.value + "'");
				}
				this.combinedSkin.AddSkin(skin);
				setLayers.Add(clothingPiece.so.partLayer);
			}
		}
		foreach (string text in this._constantSkins)
		{
			Skin skin2 = this._skeletonMecanim.Skeleton.Data.FindSkin(text);
			if (skin2 == null)
			{
				throw new Exception("Cannot find skin '" + text + "'");
			}
			this.combinedSkin.AddSkin(skin2);
		}
		foreach (StringSO stringSO2 in this._skinsToUse.value)
		{
			Skin skin3 = this._skeletonMecanim.Skeleton.Data.FindSkin(stringSO2.value);
			if (skin3 == null)
			{
				throw new Exception("Cannot find skin '" + stringSO2.value + "'");
			}
			this.combinedSkin.AddSkin(skin3);
			setLayers.Add(stringSO2);
		}
		List<StringSO> list = this._noneParts.Keys.Where<StringSO>((StringSO x) => !setLayers.Contains(x)).ToList<StringSO>();
		this.Log("Unworn layers: " + string.Join(", ", list.Select<StringSO, string>((StringSO x) => x.value)), "CreateAndSetCombinedSkin");
		foreach (StringSO stringSO3 in list)
		{
			Skin skin4 = this._skeletonMecanim.Skeleton.Data.FindSkin(this._noneParts[stringSO3].value);
			if (skin4 == null)
			{
				throw new Exception("Cannot find none-part skin '" + this._noneParts[stringSO3].value + "'");
			}
			this.combinedSkin.AddSkin(skin4);
		}
		Timing.CallDelayed(0f, Segment.EndOfFrame, delegate
		{
			this._skeletonMecanim.skeleton.SetSkin(this.combinedSkin);
			this._skeletonMecanim.skeleton.SetSlotsToSetupPose();
			this._skeletonMecanim.Update();
			this.GetComponent<PlayerSlotGraphicsComponent>().UpdateSlotColors();
		});
	}

	// Token: 0x040004FD RID: 1277
	[SerializeField]
	private RuntimeListSO<ClothingPiece> _currentPlayerClothing;

	// Token: 0x040004FE RID: 1278
	[SerializeField]
	private List<string> _constantSkins;

	// Token: 0x040004FF RID: 1279
	[SerializeField]
	private ListSO<StringSO> _skinsToUse;

	// Token: 0x04000500 RID: 1280
	[SerializeField]
	private Dictionary<StringSO, StringSO> _noneParts;

	// Token: 0x04000501 RID: 1281
	[SerializeField]
	private SkeletonMecanim _skeletonMecanim;

	// Token: 0x04000503 RID: 1283
	private Skin combinedSkin;

	// Token: 0x04000504 RID: 1284
	private bool _shouldUpdateAtEndOfFrame;
}
