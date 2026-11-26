using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x0200012B RID: 299
public class TextureSlot : MonoBehaviour
{
	// Token: 0x17000144 RID: 324
	// (get) Token: 0x06000802 RID: 2050 RVA: 0x0002217D File Offset: 0x0002037D
	// (set) Token: 0x06000803 RID: 2051 RVA: 0x00022185 File Offset: 0x00020385
	public EquipablePartTextureVariant textureVariant { get; private set; }

	// Token: 0x1400002C RID: 44
	// (add) Token: 0x06000804 RID: 2052 RVA: 0x00022190 File Offset: 0x00020390
	// (remove) Token: 0x06000805 RID: 2053 RVA: 0x000221C8 File Offset: 0x000203C8
	public event Action<TextureSlot> OnClicked;

	// Token: 0x06000806 RID: 2054 RVA: 0x000221FD File Offset: 0x000203FD
	private void OnEnable()
	{
		this._button.onClick.AddListener(new UnityAction(this.InvokeOnClicked));
	}

	// Token: 0x06000807 RID: 2055 RVA: 0x0002221B File Offset: 0x0002041B
	private void OnDisable()
	{
		this._button.onClick.RemoveListener(new UnityAction(this.InvokeOnClicked));
	}

	// Token: 0x06000808 RID: 2056 RVA: 0x0002223C File Offset: 0x0002043C
	public void Fill(EquipablePartTextureVariant textureVariant)
	{
		this._background.color = Color.white;
		this._icon.sprite = textureVariant.icon;
		this._icon.color = Color.white;
		this.textureVariant = textureVariant;
		this._button.enabled = true;
	}

	// Token: 0x06000809 RID: 2057 RVA: 0x0002228D File Offset: 0x0002048D
	public void Clear()
	{
		this._icon.sprite = null;
		this._icon.color = Color.clear;
		this._background.color = Color.clear;
		this._button.enabled = false;
	}

	// Token: 0x0600080A RID: 2058 RVA: 0x000222C7 File Offset: 0x000204C7
	private void InvokeOnClicked()
	{
		Action<TextureSlot> onClicked = this.OnClicked;
		if (onClicked == null)
		{
			return;
		}
		onClicked(this);
	}

	// Token: 0x040006BC RID: 1724
	[SerializeField]
	private Image _background;

	// Token: 0x040006BD RID: 1725
	[SerializeField]
	private Image _icon;

	// Token: 0x040006BE RID: 1726
	[SerializeField]
	private Button _button;
}
