using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000024 RID: 36
public class ScreenPuncher : MonoBehaviour
{
	// Token: 0x060000D2 RID: 210 RVA: 0x00005C98 File Offset: 0x00003E98
	private void LateUpdate()
	{
		float num = Mathf.Pow(this._trauma, (float)this._falloffExponent).ClampMax(this._maxPunchStrength) * this._strengthMultiplier.value;
		this._currentPunchAmount.value = -num;
		this._trauma -= 1f * this._falloffSpeed * Time.unscaledDeltaTime;
		this._trauma = Mathf.Clamp01(this._trauma);
	}

	// Token: 0x060000D3 RID: 211 RVA: 0x00005D0C File Offset: 0x00003F0C
	public void AddTrauma(float inTrauma)
	{
		this._trauma += inTrauma;
		this._trauma = Mathf.Clamp01(this._trauma);
	}

	// Token: 0x04000103 RID: 259
	[SerializeField]
	private float _maxPunchStrength = 4f;

	// Token: 0x04000104 RID: 260
	[SerializeField]
	private int _falloffExponent = 2;

	// Token: 0x04000105 RID: 261
	[SerializeField]
	private float _falloffSpeed = 1f;

	// Token: 0x04000106 RID: 262
	[SerializeField]
	private FloatRef _currentPunchAmount;

	// Token: 0x04000107 RID: 263
	[Space]
	[SerializeField]
	private FloatRef _strengthMultiplier;

	// Token: 0x04000108 RID: 264
	private float _trauma;
}
