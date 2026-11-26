using System;
using System.Collections.Generic;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200014E RID: 334
public class UI_StatusEffects : MonoBehaviour
{
	// Token: 0x060008E5 RID: 2277 RVA: 0x0002524C File Offset: 0x0002344C
	private void OnEnable()
	{
		this.effectsAndDurations.OnAdd_Register(new Action<StatusEffectHaver.EffectAndDuration>(this.AddStatusEffectUI));
		this.effectsAndDurations.OnRemove_Register(new Action<StatusEffectHaver.EffectAndDuration>(this.RemoveStatusEffectUI));
		foreach (StatusEffectHaver.EffectAndDuration effectAndDuration in this.effectsAndDurations)
		{
			this.AddStatusEffectUI(effectAndDuration);
		}
	}

	// Token: 0x060008E6 RID: 2278 RVA: 0x000252C8 File Offset: 0x000234C8
	private void OnDisable()
	{
		this.effectsAndDurations.OnAdd_Unregister(new Action<StatusEffectHaver.EffectAndDuration>(this.AddStatusEffectUI));
		this.effectsAndDurations.OnRemove_Unregister(new Action<StatusEffectHaver.EffectAndDuration>(this.RemoveStatusEffectUI));
	}

	// Token: 0x060008E7 RID: 2279 RVA: 0x000252F8 File Offset: 0x000234F8
	private void AddStatusEffectUI(StatusEffectHaver.EffectAndDuration effectAndDuration)
	{
		if (effectAndDuration.effect.isHidden)
		{
			return;
		}
		UI_StatusEffectElement component = Object.Instantiate<GameObject>(this.statusEffectPrefab, this.parent).GetComponent<UI_StatusEffectElement>();
		component.Initialize(effectAndDuration);
		this.effectElements.Add(effectAndDuration, component);
	}

	// Token: 0x060008E8 RID: 2280 RVA: 0x00025340 File Offset: 0x00023540
	private void RemoveStatusEffectUI(StatusEffectHaver.EffectAndDuration effectAndDuration)
	{
		if (effectAndDuration.effect.isHidden)
		{
			return;
		}
		UI_StatusEffectElement ui_StatusEffectElement;
		if (this.effectElements.TryGetValue(effectAndDuration, out ui_StatusEffectElement))
		{
			Object.Destroy(ui_StatusEffectElement.gameObject);
			this.effectElements.Remove(effectAndDuration);
		}
	}

	// Token: 0x04000774 RID: 1908
	[SerializeField]
	private Transform parent;

	// Token: 0x04000775 RID: 1909
	[SerializeField]
	private ListSO<StatusEffectHaver.EffectAndDuration> effectsAndDurations;

	// Token: 0x04000776 RID: 1910
	[SerializeField]
	private GameObject statusEffectPrefab;

	// Token: 0x04000777 RID: 1911
	private Dictionary<StatusEffectHaver.EffectAndDuration, UI_StatusEffectElement> effectElements = new Dictionary<StatusEffectHaver.EffectAndDuration, UI_StatusEffectElement>();
}
