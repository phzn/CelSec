using System;
using System.Collections.Generic;
using System.Linq;
using Spine;
using Spine.Unity;
using UnityEngine;

// Token: 0x02000112 RID: 274
public class Spine_InitialCombinedSkin : MonoBehaviour
{
	// Token: 0x06000780 RID: 1920 RVA: 0x000209C4 File Offset: 0x0001EBC4
	private void Awake()
	{
		Skin skin = new Skin("Combined");
		Skeleton skeleton = base.GetComponent<ISkeletonComponent>().Skeleton;
		foreach (Skin skin2 in skeleton.Data.Skins.Where<Skin>((Skin x) => this._skinsToCombine.Contains(x.Name)))
		{
			skin.AddSkin(skin2);
		}
		skeleton.SetSkin(skin);
		skeleton.SetToSetupPose();
	}

	// Token: 0x0400065D RID: 1629
	[SerializeField]
	[SpineSkin("", "", false, false, false)]
	private List<string> _skinsToCombine;

	// Token: 0x0400065E RID: 1630
	private const string SKIN_NAME = "Combined";
}
