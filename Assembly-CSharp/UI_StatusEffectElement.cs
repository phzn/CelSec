using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200014D RID: 333
public class UI_StatusEffectElement : MonoBehaviour
{
	// Token: 0x060008E2 RID: 2274 RVA: 0x000251CB File Offset: 0x000233CB
	public void Initialize(StatusEffectHaver.EffectAndDuration effectAndDuration)
	{
		this._effectAndDuration = effectAndDuration;
		this.icon.sprite = effectAndDuration.effect.icon;
	}

	// Token: 0x060008E3 RID: 2275 RVA: 0x000251EC File Offset: 0x000233EC
	public void Update()
	{
		if (this._effectAndDuration.maxDuration > 0f)
		{
			this.progressFill.fillAmount = Mathf.Clamp01(this._effectAndDuration.remainingDuration / this._effectAndDuration.maxDuration);
			return;
		}
		this.progressFill.fillAmount = 0f;
	}

	// Token: 0x04000771 RID: 1905
	[SerializeField]
	private Image icon;

	// Token: 0x04000772 RID: 1906
	[SerializeField]
	private Image progressFill;

	// Token: 0x04000773 RID: 1907
	private StatusEffectHaver.EffectAndDuration _effectAndDuration;
}
