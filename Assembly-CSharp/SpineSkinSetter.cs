using System;
using Spine;
using Spine.Unity;
using UnityEngine;

// Token: 0x02000116 RID: 278
public class SpineSkinSetter : MonoBehaviour
{
	// Token: 0x0600078E RID: 1934 RVA: 0x00020B7E File Offset: 0x0001ED7E
	private void Start()
	{
		this.CreateAndSetCombinedSkin();
	}

	// Token: 0x0600078F RID: 1935 RVA: 0x00020B88 File Offset: 0x0001ED88
	private void CreateAndSetCombinedSkin()
	{
		Skin skin = new Skin("combinedSkin");
		for (int i = 0; i < this.combinedSkins.Length; i++)
		{
			skin.AddSkin(this._skeltonMecanim.skeleton.Data.FindSkin(this.combinedSkins[i]));
		}
		this._skeltonMecanim.skeleton.SetSkin(skin);
		this._skeltonMecanim.skeleton.SetSlotsToSetupPose();
	}

	// Token: 0x04000663 RID: 1635
	[SpineSkin("", "", false, false, false)]
	public string[] combinedSkins;

	// Token: 0x04000664 RID: 1636
	[SerializeField]
	private SkeletonMecanim _skeltonMecanim;
}
