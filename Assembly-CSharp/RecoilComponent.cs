using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000E5 RID: 229
public class RecoilComponent : MonoBehaviour
{
	// Token: 0x0600068B RID: 1675 RVA: 0x0001CF42 File Offset: 0x0001B142
	public void AddRecoilFromJump()
	{
		this.AddRecoil(this._jumpingRecoil, this._jumpingStagger);
	}

	// Token: 0x0600068C RID: 1676 RVA: 0x0001CF56 File Offset: 0x0001B156
	public void AddRecoilFromFire()
	{
		this.AddRecoil(this._currentWeapon.value.recoil.value, this._currentWeapon.value.stagger.value);
	}

	// Token: 0x0600068D RID: 1677 RVA: 0x0001CF88 File Offset: 0x0001B188
	public void AddRecoil(float amount, float stagger)
	{
		if (this._currentStagger < stagger)
		{
			this._currentStagger = stagger;
		}
		this._playerRecoil.value += amount;
		this._playerRecoil.value = Mathf.Clamp01(this._playerRecoil.value);
	}

	// Token: 0x0600068E RID: 1678 RVA: 0x0001CFC8 File Offset: 0x0001B1C8
	private void Update()
	{
		if (this._currentWeapon.value == null)
		{
			return;
		}
		if (this._isWalking.value)
		{
			float value = this._currentWeapon.value.walkingRecoil.value;
			if (value > this._playerRecoil.value)
			{
				this._playerRecoil.value = Mathf.MoveTowards(this._playerRecoil.value, value, this._walkingRecoilSpeed * Time.deltaTime);
			}
		}
		if (this._isSprinting.value)
		{
			this._playerRecoil.value = Mathf.Max(this._playerRecoil.value, this._runningRecoil);
		}
		if (this._currentStagger > 0f)
		{
			this._currentStagger -= Time.deltaTime;
			this._currentStagger = Mathf.Clamp01(this._currentStagger);
		}
		if (this._playerRecoil.value > 0f && this._currentStagger <= 0f)
		{
			this._playerRecoil.value -= Time.deltaTime * this._currentWeapon.value.recoilFalloff.value;
			this._playerRecoil.value = Mathf.Clamp01(this._playerRecoil.value);
		}
	}

	// Token: 0x0400057F RID: 1407
	[SerializeField]
	private FloatRef _playerRecoil;

	// Token: 0x04000580 RID: 1408
	[SerializeField]
	private float _walkingRecoilSpeed = 0.4f;

	// Token: 0x04000581 RID: 1409
	[SerializeField]
	private float _runningRecoil = 0.7f;

	// Token: 0x04000582 RID: 1410
	[SerializeField]
	private float _jumpingRecoil = 0.7f;

	// Token: 0x04000583 RID: 1411
	[SerializeField]
	private float _jumpingStagger = 0.3f;

	// Token: 0x04000584 RID: 1412
	[SerializeField]
	private BoolRef _isWalking;

	// Token: 0x04000585 RID: 1413
	[SerializeField]
	private BoolRef _isSprinting;

	// Token: 0x04000586 RID: 1414
	[SerializeField]
	private ReferenceSO<Weapon> _currentWeapon;

	// Token: 0x04000587 RID: 1415
	private float _currentStagger;
}
