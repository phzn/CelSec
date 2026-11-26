using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using WorkflowSO;

// Token: 0x020000AE RID: 174
public class Menu_CharacterCustomization_TabButton : MonoBehaviour
{
	// Token: 0x170000CC RID: 204
	// (get) Token: 0x06000520 RID: 1312 RVA: 0x00018082 File Offset: 0x00016282
	// (set) Token: 0x06000521 RID: 1313 RVA: 0x0001808A File Offset: 0x0001628A
	public StringSO layerID { get; private set; }

	// Token: 0x06000522 RID: 1314 RVA: 0x00018093 File Offset: 0x00016293
	private void OnValidate()
	{
		this.SetAsSelected(false);
		base.GetComponentInChildren<TextMeshProUGUI>().text = this.layerID.value;
	}

	// Token: 0x06000523 RID: 1315 RVA: 0x000180B4 File Offset: 0x000162B4
	public void SetAsSelected(bool isSelected)
	{
		base.GetComponent<Button>().image.color = (isSelected ? this._activeColor.value : this._inactiveColor.value);
		this._lightingImage.color = (isSelected ? this._lightingImageActive : this._lightingImageInactive);
	}

	// Token: 0x06000524 RID: 1316 RVA: 0x00018108 File Offset: 0x00016308
	private void OnEnable()
	{
		base.GetComponent<Button>().onClick.AddListener(new UnityAction(this.ShowSlots));
	}

	// Token: 0x06000525 RID: 1317 RVA: 0x00018126 File Offset: 0x00016326
	private void OnDisable()
	{
		base.GetComponent<Button>().onClick.RemoveListener(new UnityAction(this.ShowSlots));
	}

	// Token: 0x06000526 RID: 1318 RVA: 0x00018144 File Offset: 0x00016344
	private void ShowSlots()
	{
		base.GetComponentInParent<Menu_CharacterCustomization>().ShowSlots(this.layerID);
	}

	// Token: 0x04000441 RID: 1089
	[SerializeField]
	private ColorSO _activeColor;

	// Token: 0x04000442 RID: 1090
	[SerializeField]
	private ColorSO _inactiveColor;

	// Token: 0x04000443 RID: 1091
	[SerializeField]
	private Image _lightingImage;

	// Token: 0x04000444 RID: 1092
	[SerializeField]
	private Color _lightingImageActive;

	// Token: 0x04000445 RID: 1093
	[SerializeField]
	private Color _lightingImageInactive;
}
