using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200008C RID: 140
public class HUD_CursorAmmoWarning : MonoBehaviour
{
	// Token: 0x0600044F RID: 1103 RVA: 0x0001473C File Offset: 0x0001293C
	private void Update()
	{
		if (this._isGamepadMode.value || this._currentWeapon.value == null)
		{
			this._canvas.enabled = false;
			return;
		}
		this._canvas.enabled = true;
		float num = this._currentWeapon.value.currentAmmo.value + this._currentWeapon.value.reserveAmmoCurrent.value;
		int num2 = (int)this._currentWeapon.value.ammoCapacity.value + (int)this._currentWeapon.value.reserveAmmoMax.value;
		if (this._currentWeapon.value.infiniteReserveAmmo)
		{
			num = (float)num2;
		}
		if (num <= 0f)
		{
			this._warningText.gameObject.SetActive(false);
			this._errorText.gameObject.SetActive(true);
		}
		else if (num <= (float)num2 * this._warningThreshold)
		{
			this._warningText.gameObject.SetActive(true);
			this._errorText.gameObject.SetActive(false);
		}
		else
		{
			this._warningText.gameObject.SetActive(false);
			this._errorText.gameObject.SetActive(false);
		}
		Vector3 mousePosition = Input.mousePosition;
		this._warningText.position = mousePosition;
		this._errorText.position = mousePosition;
	}

	// Token: 0x0400039A RID: 922
	[SerializeField]
	private float _warningThreshold = 0.2f;

	// Token: 0x0400039B RID: 923
	[SerializeField]
	private BoolRef _isGamepadMode;

	// Token: 0x0400039C RID: 924
	[SerializeField]
	private RectTransform _warningText;

	// Token: 0x0400039D RID: 925
	[SerializeField]
	private RectTransform _errorText;

	// Token: 0x0400039E RID: 926
	[SerializeField]
	private Canvas _canvas;

	// Token: 0x0400039F RID: 927
	[SerializeField]
	private ReferenceSO<Weapon> _currentWeapon;
}
