using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000142 RID: 322
public class UI_Crosshair : MonoBehaviour
{
	// Token: 0x060008B1 RID: 2225 RVA: 0x00024610 File Offset: 0x00022810
	private void OnEnable()
	{
		this._startPositionTop = this._crosshairGO.transform.GetChild(0).GetComponent<RectTransform>().anchoredPosition.y;
		this._startPositionBot = this._crosshairGO.transform.GetChild(1).GetComponent<RectTransform>().anchoredPosition.y;
		this._startPositionLeft = this._crosshairGO.transform.GetChild(2).GetComponent<RectTransform>().anchoredPosition.x;
		this._startPositionRight = this._crosshairGO.transform.GetChild(3).GetComponent<RectTransform>().anchoredPosition.x;
		Cursor.visible = false;
	}

	// Token: 0x060008B2 RID: 2226 RVA: 0x000246BB File Offset: 0x000228BB
	private void OnDisable()
	{
		Cursor.visible = true;
	}

	// Token: 0x060008B3 RID: 2227 RVA: 0x000246C4 File Offset: 0x000228C4
	private void Update()
	{
		this._crosshairGO.transform.position = Input.mousePosition;
		if (this._blockers.All<BoolRef>((BoolRef b) => !b.value))
		{
			Cursor.visible = false;
			this._crosshairGO.SetActive(true);
			this.UpdateCrosshairHairs();
			return;
		}
		Cursor.visible = !this._isGamepadMode.value;
		this._crosshairGO.SetActive(false);
	}

	// Token: 0x060008B4 RID: 2228 RVA: 0x0002474C File Offset: 0x0002294C
	private void UpdateCrosshairHairs()
	{
		if (this._currentWeapon.value == null)
		{
			return;
		}
		Component child = this._crosshairGO.transform.GetChild(0);
		Transform child2 = this._crosshairGO.transform.GetChild(1);
		Transform child3 = this._crosshairGO.transform.GetChild(2);
		Transform child4 = this._crosshairGO.transform.GetChild(3);
		float value = this._currentRecoil.value;
		float num = Mathf.Lerp(0f, this._currentWeapon.value.spreadMax.value, value) * this._movementPerSpread;
		child.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, this._startPositionTop + num);
		child2.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, this._startPositionBot - num);
		child3.GetComponent<RectTransform>().anchoredPosition = new Vector2(this._startPositionLeft - num, 0f);
		child4.GetComponent<RectTransform>().anchoredPosition = new Vector2(this._startPositionRight + num, 0f);
	}

	// Token: 0x04000742 RID: 1858
	[SerializeField]
	private GameObject _crosshairGO;

	// Token: 0x04000743 RID: 1859
	[SerializeField]
	private FloatRef _currentRecoil;

	// Token: 0x04000744 RID: 1860
	[SerializeField]
	private ReferenceSO<Weapon> _currentWeapon;

	// Token: 0x04000745 RID: 1861
	[SerializeField]
	private float _movementPerSpread = 240f;

	// Token: 0x04000746 RID: 1862
	[SerializeField]
	private List<BoolRef> _blockers;

	// Token: 0x04000747 RID: 1863
	[SerializeField]
	private BoolRef _isGamepadMode;

	// Token: 0x04000748 RID: 1864
	private float _startPositionTop;

	// Token: 0x04000749 RID: 1865
	private float _startPositionBot;

	// Token: 0x0400074A RID: 1866
	private float _startPositionLeft;

	// Token: 0x0400074B RID: 1867
	private float _startPositionRight;
}
