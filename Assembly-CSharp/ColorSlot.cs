using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x02000034 RID: 52
public class ColorSlot : MonoBehaviour
{
	// Token: 0x17000028 RID: 40
	// (get) Token: 0x0600013F RID: 319 RVA: 0x00007879 File Offset: 0x00005A79
	// (set) Token: 0x06000140 RID: 320 RVA: 0x00007881 File Offset: 0x00005A81
	public int colorVariant { get; private set; }

	// Token: 0x14000001 RID: 1
	// (add) Token: 0x06000141 RID: 321 RVA: 0x0000788C File Offset: 0x00005A8C
	// (remove) Token: 0x06000142 RID: 322 RVA: 0x000078C4 File Offset: 0x00005AC4
	public event Action<ColorSlot> OnClicked;

	// Token: 0x06000143 RID: 323 RVA: 0x000078F9 File Offset: 0x00005AF9
	private void OnEnable()
	{
		this._button.onClick.AddListener(new UnityAction(this.InvokeOnClicked));
	}

	// Token: 0x06000144 RID: 324 RVA: 0x00007917 File Offset: 0x00005B17
	private void OnDisable()
	{
		this._button.onClick.RemoveListener(new UnityAction(this.InvokeOnClicked));
	}

	// Token: 0x06000145 RID: 325 RVA: 0x00007935 File Offset: 0x00005B35
	public void Fill(int colorVariant, Color iconColor)
	{
		this._background.color = Color.white;
		this._icon.color = iconColor;
		this.colorVariant = colorVariant;
		this._button.enabled = true;
	}

	// Token: 0x06000146 RID: 326 RVA: 0x00007966 File Offset: 0x00005B66
	public void Clear()
	{
		this._icon.sprite = null;
		this._icon.color = Color.clear;
		this._background.color = Color.clear;
		this._button.enabled = false;
	}

	// Token: 0x06000147 RID: 327 RVA: 0x000079A0 File Offset: 0x00005BA0
	private void InvokeOnClicked()
	{
		Action<ColorSlot> onClicked = this.OnClicked;
		if (onClicked == null)
		{
			return;
		}
		onClicked(this);
	}

	// Token: 0x04000169 RID: 361
	[SerializeField]
	private Image _background;

	// Token: 0x0400016A RID: 362
	[SerializeField]
	private Image _icon;

	// Token: 0x0400016B RID: 363
	[SerializeField]
	private Button _button;
}
