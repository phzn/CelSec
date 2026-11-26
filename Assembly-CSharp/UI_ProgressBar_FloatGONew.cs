using System;
using UnityEngine;
using UnityEngine.UI;
using WorkflowSO;

// Token: 0x02000149 RID: 329
public class UI_ProgressBar_FloatGONew : MonoBehaviour
{
	// Token: 0x060008D0 RID: 2256 RVA: 0x00024C5E File Offset: 0x00022E5E
	private void OnEnable()
	{
		this._value.runtimeSO.OnChange_Register(new Action<float>(this.UpdateFill), true);
	}

	// Token: 0x060008D1 RID: 2257 RVA: 0x00024C7D File Offset: 0x00022E7D
	private void OnDisable()
	{
		this._value.runtimeSO.OnChange_Unregister(new Action<float>(this.UpdateFill));
	}

	// Token: 0x060008D2 RID: 2258 RVA: 0x00024C9B File Offset: 0x00022E9B
	private void UpdateFill(float newFill)
	{
		this._fill.fillAmount = newFill;
	}

	// Token: 0x04000763 RID: 1891
	[SerializeField]
	private FloatGONew _value;

	// Token: 0x04000764 RID: 1892
	[SerializeField]
	private Image _fill;
}
