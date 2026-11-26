using System;
using System.Collections.Generic;
using System.Linq;
using QuickLog;
using Spine;
using Spine.Unity;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200002D RID: 45
[RequireComponent(typeof(CharacterPuppetConfigHolder))]
public class CharacterPuppetPartComponent : MonoBehaviour, ILoggable
{
	// Token: 0x1700001C RID: 28
	// (get) Token: 0x06000107 RID: 263 RVA: 0x00006AD2 File Offset: 0x00004CD2
	// (set) Token: 0x06000108 RID: 264 RVA: 0x00006ADA File Offset: 0x00004CDA
	public bool debugMessages { get; private set; }

	// Token: 0x06000109 RID: 265 RVA: 0x00006AE3 File Offset: 0x00004CE3
	private void OnValidate()
	{
		if (this._configHolder == null)
		{
			this._configHolder = base.GetComponent<CharacterPuppetConfigHolder>();
		}
	}

	// Token: 0x0600010A RID: 266 RVA: 0x00006B00 File Offset: 0x00004D00
	private void LateUpdate()
	{
		if (!this._regenerateSkinAtEndOfFrame)
		{
			return;
		}
		this._configHolder.runtimeConfig.onValidate -= this.QueueUpdate;
		this._configHolder.runtimeConfig.onValidate += this.QueueUpdate;
		this.GenerateAndSetCombinedSkin(this._configHolder.runtimeConfig);
		this._regenerateSkinAtEndOfFrame = false;
	}

	// Token: 0x0600010B RID: 267 RVA: 0x00006B68 File Offset: 0x00004D68
	private void GenerateAndSetCombinedSkin(CharacterPuppetConfig config)
	{
		Skeleton skeleton = this._skeletonComponent.skeleton;
		IEnumerable<StringSO> parts = config.partsByPartType.Values;
		IEnumerable<Skin> enumerable = skeleton.Data.Skins.Where<Skin>((Skin x) => parts.Select<StringSO, string>((StringSO part) => part.value).Contains(x.Name));
		Skin skin = new Skin("Combined");
		foreach (Skin skin2 in enumerable)
		{
			skin.AddSkin(skin2);
		}
		skeleton.SetSkin(skin);
		skeleton.SetToSetupPose();
	}

	// Token: 0x0600010C RID: 268 RVA: 0x00006C08 File Offset: 0x00004E08
	private void QueueUpdate()
	{
		this._regenerateSkinAtEndOfFrame = true;
	}

	// Token: 0x04000144 RID: 324
	[SerializeField]
	private SkeletonMecanim _skeletonComponent;

	// Token: 0x04000145 RID: 325
	[SerializeField]
	private CharacterPuppetConfigHolder _configHolder;

	// Token: 0x04000147 RID: 327
	private bool _regenerateSkinAtEndOfFrame = true;
}
