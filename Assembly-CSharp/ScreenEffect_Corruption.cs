using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000F2 RID: 242
public class ScreenEffect_Corruption : MonoBehaviour
{
	// Token: 0x060006CF RID: 1743 RVA: 0x0001E7F4 File Offset: 0x0001C9F4
	private void OnEnable()
	{
		this._corruptionCurrent.OnChange_Register(new Action<float>(this.UpdateEffect), true);
		this._corruptionMax.OnChange_Register(new Action<float>(this.UpdateEffect), true);
	}

	// Token: 0x060006D0 RID: 1744 RVA: 0x0001E828 File Offset: 0x0001CA28
	private void OnDisable()
	{
		this._corruptionCurrent.OnChange_Unregister(new Action<float>(this.UpdateEffect));
		this._corruptionMax.OnChange_Unregister(new Action<float>(this.UpdateEffect));
		this._corrutpionEffectMaterial.SetFloat("_Strength", 0f);
	}

	// Token: 0x060006D1 RID: 1745 RVA: 0x0001E878 File Offset: 0x0001CA78
	private void UpdateEffect(float _)
	{
		float num = this._corruptionCurrent.value / this._corruptionMax.value;
		float num2 = this._effectAmount * Mathf.Pow(num, this._effectExponent);
		this._corrutpionEffectMaterial.SetFloat("_Strength", num2);
	}

	// Token: 0x040005CB RID: 1483
	[SerializeField]
	[Range(0f, 1f)]
	private float _effectAmount;

	// Token: 0x040005CC RID: 1484
	[SerializeField]
	private FloatRef _corruptionCurrent;

	// Token: 0x040005CD RID: 1485
	[SerializeField]
	private FloatRef _corruptionMax;

	// Token: 0x040005CE RID: 1486
	[SerializeField]
	private Material _corrutpionEffectMaterial;

	// Token: 0x040005CF RID: 1487
	[SerializeField]
	[Range(1f, 5f)]
	private float _effectExponent = 2f;
}
