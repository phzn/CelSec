using System;
using TMPro;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000A8 RID: 168
public class Label_Price : MonoBehaviour
{
	// Token: 0x060004E5 RID: 1253 RVA: 0x00016905 File Offset: 0x00014B05
	private void OnEnable()
	{
		this._currentGold.OnChange_Register(new Action<float>(this.UpdateLabelColor), true);
	}

	// Token: 0x060004E6 RID: 1254 RVA: 0x0001691F File Offset: 0x00014B1F
	private void OnDisable()
	{
		this._currentGold.OnChange_Unregister(new Action<float>(this.UpdateLabelColor));
	}

	// Token: 0x060004E7 RID: 1255 RVA: 0x00016938 File Offset: 0x00014B38
	public void SetPrice(float price)
	{
		this._price = price;
		this.UpdateLabelColor(this._currentGold.value);
	}

	// Token: 0x060004E8 RID: 1256 RVA: 0x00016952 File Offset: 0x00014B52
	public void SetPrice(Entity priceHaver)
	{
		this.SetPrice((float)priceHaver.Get<PriceHaver>().price);
	}

	// Token: 0x060004E9 RID: 1257 RVA: 0x00016968 File Offset: 0x00014B68
	private void UpdateLabelColor(float newValue)
	{
		this._tmText.text = this._price.ToString("#,0");
		this._tmText.color = ((newValue >= this._price) ? this.colorAfford.value : this.colorCantAfford.value);
	}

	// Token: 0x0400040F RID: 1039
	[SerializeField]
	private FloatSO _currentGold;

	// Token: 0x04000410 RID: 1040
	[SerializeField]
	private ColorSO colorAfford;

	// Token: 0x04000411 RID: 1041
	[SerializeField]
	private ColorSO colorCantAfford;

	// Token: 0x04000412 RID: 1042
	[SerializeField]
	private TextMeshProUGUI _tmText;

	// Token: 0x04000413 RID: 1043
	private float _price = float.MaxValue;
}
