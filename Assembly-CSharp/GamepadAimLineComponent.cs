using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000161 RID: 353
public class GamepadAimLineComponent : MonoBehaviour
{
	// Token: 0x06000970 RID: 2416 RVA: 0x00026755 File Offset: 0x00024955
	private void OnDisable()
	{
		this.SetAimingActive(false);
		Sequence aimSequence = this._aimSequence;
		if (aimSequence == null)
		{
			return;
		}
		aimSequence.Kill(false);
	}

	// Token: 0x06000971 RID: 2417 RVA: 0x00026770 File Offset: 0x00024970
	private void LateUpdate()
	{
		GunView gunView = this.characterPuppetAimBoneComponent.gunView;
		if (gunView != this._currentGunView)
		{
			if (this._currentGunView != null)
			{
				this.SetGunLinesActive(this._currentGunView, false);
			}
			this._currentGunView = gunView;
			if (this._currentGunView != null)
			{
				this.SetGunLinesActive(this._currentGunView, this._isAiming);
			}
		}
		bool flag;
		if (this._isGamepadAimingSO.value)
		{
			flag = !this._blockers.Any<BoolRef>((BoolRef x) => x.value);
		}
		else
		{
			flag = false;
		}
		bool flag2 = flag;
		if (flag2 != this._isAiming)
		{
			this.SetAimingActive(flag2);
		}
		if (!this._isAiming || this._currentGunView == null)
		{
			return;
		}
		this.UpdateAimLines();
	}

	// Token: 0x06000972 RID: 2418 RVA: 0x00026844 File Offset: 0x00024A44
	private void SetAimingActive(bool isAiming)
	{
		this._isAiming = isAiming;
		if (this._currentGunView != null)
		{
			this.SetGunLinesActive(this._currentGunView, isAiming);
		}
		Sequence aimSequence = this._aimSequence;
		if (aimSequence != null)
		{
			aimSequence.Kill(false);
		}
		if (!isAiming || this._currentGunView == null)
		{
			return;
		}
		this._currentFocusBonus = this._focusBonusAngle;
		this._currentPunchOffset = 0f;
		this._masterAlpha = 0f;
		this.UpdateAimLines();
		this._aimSequence = DOTween.Sequence().SetTarget(this);
		this._aimSequence.Append(DOTween.To(() => this._currentFocusBonus, delegate(float x)
		{
			this._currentFocusBonus = x;
		}, 0f, this._focusDuration).SetEase(this._focusEase));
		if (this._fadeInDuration > 0f)
		{
			this._aimSequence.Join(DOTween.To(() => this._masterAlpha, delegate(float x)
			{
				this._masterAlpha = x;
			}, 1f, this._fadeInDuration));
		}
		else
		{
			this._masterAlpha = 1f;
		}
		this._currentPunchOffset = this._punchAmount;
		this._aimSequence.Join(DOTween.To(() => this._currentPunchOffset, delegate(float x)
		{
			this._currentPunchOffset = x;
		}, 0f, this._punchDuration).SetEase(this._punchEase));
	}

	// Token: 0x06000973 RID: 2419 RVA: 0x000269A8 File Offset: 0x00024BA8
	private void UpdateAimLines()
	{
		float value = this._currentRecoil.value;
		float value2 = this._currentWeapon.value.spreadMin.value;
		float value3 = this._currentWeapon.value.spreadMax.value;
		float num = Mathf.Lerp(value2, value3, value);
		float num2 = this._baseSpreadAngle + num * this._degreesPerSpread + this._currentFocusBonus;
		float num3 = ((this._focusBonusAngle > 0.001f) ? (this._currentFocusBonus / this._focusBonusAngle) : 0f);
		float num4 = (this._recoilAffectsAlpha ? Mathf.Clamp01(num3 + value) : num3);
		float num5 = Mathf.Lerp(this._focusedAlpha, this._unfocusedAlpha, num4) * this._masterAlpha;
		Color startColor = this._startColor;
		startColor.a *= num5;
		Color endColor = this._endColor;
		endColor.a *= num5;
		float num6 = Time.time * this._scrollSpeed;
		float num7 = Mathf.Max(0.001f, this._baseWidth + this._currentPunchOffset);
		Vector3 vector = Quaternion.Euler(0f, 0f, num2) * Vector3.right;
		Vector3 vector2 = Quaternion.Euler(0f, 0f, -num2) * Vector3.right;
		this.DrawRayLocal(this._currentGunView.gamepadAimLineTop, vector);
		this.ApplyLineVisuals(this._currentGunView.gamepadAimLineTop, startColor, endColor, num7, num6);
		this.DrawRayLocal(this._currentGunView.gamepadAimLineBottom, vector2);
		this.ApplyLineVisuals(this._currentGunView.gamepadAimLineBottom, startColor, endColor, num7, num6);
	}

	// Token: 0x06000974 RID: 2420 RVA: 0x00026B43 File Offset: 0x00024D43
	private void SetGunLinesActive(GunView gv, bool active)
	{
		gv.gamepadAimLineTop.gameObject.SetActive(active);
		gv.gamepadAimLineBottom.gameObject.SetActive(active);
	}

	// Token: 0x06000975 RID: 2421 RVA: 0x00026B68 File Offset: 0x00024D68
	private void ApplyLineVisuals(LineRenderer line, Color start, Color end, float width, float scrollX)
	{
		line.startColor = start;
		line.endColor = end;
		line.startWidth = width;
		line.endWidth = width;
		line.widthMultiplier = 1f;
		line.material.mainTextureOffset = line.material.mainTextureOffset.Copy(new float?(scrollX), null);
	}

	// Token: 0x06000976 RID: 2422 RVA: 0x00026BC9 File Offset: 0x00024DC9
	private void DrawRayLocal(LineRenderer line, Vector3 localDirection)
	{
		line.SetPosition(0, Vector3.zero);
		line.SetPosition(1, localDirection * this._laserDistance);
	}

	// Token: 0x040007E8 RID: 2024
	[Header("Input & Weapon State")]
	[SerializeField]
	private BoolSO _isGamepadAimingSO;

	// Token: 0x040007E9 RID: 2025
	[SerializeField]
	private ReferenceSO<Weapon> _currentWeapon;

	// Token: 0x040007EA RID: 2026
	[SerializeField]
	private FloatRef _currentRecoil;

	// Token: 0x040007EB RID: 2027
	[SerializeField]
	private List<BoolRef> _blockers;

	// Token: 0x040007EC RID: 2028
	[SerializeField]
	private CharacterPuppetAimBoneComponent characterPuppetAimBoneComponent;

	// Token: 0x040007ED RID: 2029
	[Header("Colors & Width")]
	[SerializeField]
	private Color _startColor = Color.white;

	// Token: 0x040007EE RID: 2030
	[SerializeField]
	private Color _endColor = Color.white;

	// Token: 0x040007EF RID: 2031
	[SerializeField]
	private float _baseWidth = 0.05f;

	// Token: 0x040007F0 RID: 2032
	[Header("Focus Alpha")]
	[Range(0f, 1f)]
	[SerializeField]
	private float _unfocusedAlpha = 0.15f;

	// Token: 0x040007F1 RID: 2033
	[Range(0f, 1f)]
	[SerializeField]
	private float _focusedAlpha = 1f;

	// Token: 0x040007F2 RID: 2034
	[SerializeField]
	private bool _recoilAffectsAlpha = true;

	// Token: 0x040007F3 RID: 2035
	[Header("Aim & Raycast Setup")]
	[SerializeField]
	private float _laserDistance = 15f;

	// Token: 0x040007F4 RID: 2036
	[Header("Spread & Recoil")]
	[Tooltip("Multiplier converting weapon spread value to degrees. Increase if recoil is too subtle.")]
	[SerializeField]
	private float _degreesPerSpread = 15f;

	// Token: 0x040007F5 RID: 2037
	[Tooltip("Minimum baseline spread angle in degrees.")]
	[SerializeField]
	private float _baseSpreadAngle = 0.5f;

	// Token: 0x040007F6 RID: 2038
	[Header("Aim Focus Effect")]
	[Tooltip("Extra spread angle when first aiming before it focuses down.")]
	[SerializeField]
	private float _focusBonusAngle = 10f;

	// Token: 0x040007F7 RID: 2039
	[SerializeField]
	private float _focusDuration = 0.2f;

	// Token: 0x040007F8 RID: 2040
	[SerializeField]
	private Ease _focusEase = Ease.OutCubic;

	// Token: 0x040007F9 RID: 2041
	[Header("Fade In")]
	[SerializeField]
	private float _fadeInDuration = 0.1f;

	// Token: 0x040007FA RID: 2042
	[Header("Scale Punch")]
	[SerializeField]
	private float _punchAmount = 0.02f;

	// Token: 0x040007FB RID: 2043
	[SerializeField]
	private float _punchDuration = 0.15f;

	// Token: 0x040007FC RID: 2044
	[SerializeField]
	private Ease _punchEase = Ease.OutQuad;

	// Token: 0x040007FD RID: 2045
	[Header("Texture Scroll")]
	[SerializeField]
	private float _scrollSpeed = -0.5f;

	// Token: 0x040007FE RID: 2046
	private GunView _currentGunView;

	// Token: 0x040007FF RID: 2047
	private float _currentFocusBonus;

	// Token: 0x04000800 RID: 2048
	private float _currentPunchOffset;

	// Token: 0x04000801 RID: 2049
	private float _masterAlpha;

	// Token: 0x04000802 RID: 2050
	private Sequence _aimSequence;

	// Token: 0x04000803 RID: 2051
	private bool _isAiming;
}
