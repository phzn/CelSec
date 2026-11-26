using System;
using System.Collections.Generic;
using QuickLog;
using Spine;
using Spine.Unity;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200002B RID: 43
[DefaultExecutionOrder(100000)]
[RequireComponent(typeof(CharacterPuppetConfigHolder))]
public class CharacterPuppetColorComponent : MonoBehaviour, ILoggable
{
	// Token: 0x17000019 RID: 25
	// (get) Token: 0x060000F8 RID: 248 RVA: 0x00006868 File Offset: 0x00004A68
	// (set) Token: 0x060000F9 RID: 249 RVA: 0x00006870 File Offset: 0x00004A70
	public bool debugMessages { get; private set; }

	// Token: 0x060000FA RID: 250 RVA: 0x00006879 File Offset: 0x00004A79
	private void OnValidate()
	{
		if (this._configHolder == null)
		{
			this._configHolder = base.GetComponent<CharacterPuppetConfigHolder>();
		}
	}

	// Token: 0x060000FB RID: 251 RVA: 0x00006895 File Offset: 0x00004A95
	private void OnEnable()
	{
		this._regenerateSkinAtEndOfFrame = true;
	}

	// Token: 0x060000FC RID: 252 RVA: 0x000068A0 File Offset: 0x00004AA0
	private void LateUpdate()
	{
		if (!this._regenerateSkinAtEndOfFrame)
		{
			return;
		}
		this.Log("Regenerate skin of puppet " + base.name, "LateUpdate");
		this._configHolder.runtimeConfig.onValidate -= this.QueueUpdate;
		this._configHolder.runtimeConfig.onValidate += this.QueueUpdate;
		this.SetColors(this._configHolder.runtimeConfig);
		this._regenerateSkinAtEndOfFrame = false;
	}

	// Token: 0x060000FD RID: 253 RVA: 0x00006924 File Offset: 0x00004B24
	private void SetColors(CharacterPuppetConfig config)
	{
		foreach (KeyValuePair<ListSO<StringSO>, Color> keyValuePair in config.colorBySlotNameLists)
		{
			ListSO<StringSO> listSO;
			Color color;
			keyValuePair.Deconstruct(out listSO, out color);
			ListSO<StringSO> listSO2 = listSO;
			Color color2 = color;
			foreach (StringSO stringSO in listSO2)
			{
				if (stringSO == null)
				{
					Debug.LogError(listSO2.name + " has a null. Remove it or set it!", listSO2);
				}
				else if (string.IsNullOrEmpty(stringSO.value))
				{
					Debug.LogError(string.Concat(new string[] { "Slot name '", stringSO.name, "' in '", base.name, "' is empty. This SO is supposed to contain the name of a slot!" }), stringSO);
				}
				else
				{
					Slot slot = this._skeletonComponent.skeleton.FindSlot(stringSO.value);
					if (slot != null)
					{
						slot.SetColor(color2);
					}
				}
			}
		}
	}

	// Token: 0x060000FE RID: 254 RVA: 0x00006A54 File Offset: 0x00004C54
	private void QueueUpdate()
	{
		this._regenerateSkinAtEndOfFrame = true;
	}

	// Token: 0x0400013E RID: 318
	[SerializeField]
	private SkeletonMecanim _skeletonComponent;

	// Token: 0x0400013F RID: 319
	[SerializeField]
	private CharacterPuppetConfigHolder _configHolder;

	// Token: 0x04000141 RID: 321
	private bool _regenerateSkinAtEndOfFrame = true;
}
