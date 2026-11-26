using System;
using TMPro;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000EE RID: 238
public class Scrapper : MonoBehaviour
{
	// Token: 0x060006BF RID: 1727 RVA: 0x0001E454 File Offset: 0x0001C654
	private void Update()
	{
		int num = (int)this._currentScrap.value;
		int num2 = (int)this._creditPerScrap.value * num;
		this._scrapAmountText.text = num.ToString();
		this._creditYieldText.text = num2.ToString();
	}

	// Token: 0x060006C0 RID: 1728 RVA: 0x0001E4A4 File Offset: 0x0001C6A4
	public void Scrap()
	{
		if (this._currentScrap.value > 0f)
		{
			int num = (int)(this._creditPerScrap.value * this._currentScrap.value);
			this._currentGold.value += (float)num;
			this._currentScrap.value = 0f;
			this._OnScrap.Invoke((float)num);
		}
	}

	// Token: 0x040005B8 RID: 1464
	[SerializeField]
	private TextMeshProUGUI _scrapAmountText;

	// Token: 0x040005B9 RID: 1465
	[SerializeField]
	private TextMeshProUGUI _creditYieldText;

	// Token: 0x040005BA RID: 1466
	[SerializeField]
	private FloatRef _currentScrap;

	// Token: 0x040005BB RID: 1467
	[SerializeField]
	private FloatRef _currentGold;

	// Token: 0x040005BC RID: 1468
	[SerializeField]
	private FloatRef _creditPerScrap;

	// Token: 0x040005BD RID: 1469
	[SerializeField]
	private Event<float> _OnScrap;
}
