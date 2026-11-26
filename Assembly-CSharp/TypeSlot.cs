using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x02000139 RID: 313
public class TypeSlot : MonoBehaviour
{
	// Token: 0x1700014C RID: 332
	// (get) Token: 0x06000871 RID: 2161 RVA: 0x000239C0 File Offset: 0x00021BC0
	// (set) Token: 0x06000872 RID: 2162 RVA: 0x000239C8 File Offset: 0x00021BC8
	public EquipablePartTypeVariant typeVariant { get; private set; }

	// Token: 0x14000033 RID: 51
	// (add) Token: 0x06000873 RID: 2163 RVA: 0x000239D4 File Offset: 0x00021BD4
	// (remove) Token: 0x06000874 RID: 2164 RVA: 0x00023A0C File Offset: 0x00021C0C
	public event Action<TypeSlot> OnClicked;

	// Token: 0x06000875 RID: 2165 RVA: 0x00023A41 File Offset: 0x00021C41
	private void OnEnable()
	{
		this._button.onClick.AddListener(new UnityAction(this.InvokeOnClicked));
	}

	// Token: 0x06000876 RID: 2166 RVA: 0x00023A5F File Offset: 0x00021C5F
	private void OnDisable()
	{
		this._button.onClick.RemoveListener(new UnityAction(this.InvokeOnClicked));
	}

	// Token: 0x06000877 RID: 2167 RVA: 0x00023A7D File Offset: 0x00021C7D
	public void Fill(EquipablePartTypeVariant typeVariant)
	{
		this._icon.color = Color.white;
		this._letterText.gameObject.SetActive(true);
		this.typeVariant = typeVariant;
		this._button.enabled = true;
	}

	// Token: 0x06000878 RID: 2168 RVA: 0x00023AB3 File Offset: 0x00021CB3
	public void Clear()
	{
		this._letterText.gameObject.SetActive(false);
		this._icon.color = Color.clear;
		this._button.enabled = false;
	}

	// Token: 0x06000879 RID: 2169 RVA: 0x00023AE2 File Offset: 0x00021CE2
	private void InvokeOnClicked()
	{
		Action<TypeSlot> onClicked = this.OnClicked;
		if (onClicked == null)
		{
			return;
		}
		onClicked(this);
	}

	// Token: 0x04000707 RID: 1799
	[SerializeField]
	private Image _icon;

	// Token: 0x04000708 RID: 1800
	[SerializeField]
	private TextMeshProUGUI _letterText;

	// Token: 0x04000709 RID: 1801
	[SerializeField]
	private Button _button;
}
