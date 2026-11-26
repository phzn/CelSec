using System;
using UnityEngine;

// Token: 0x020000D7 RID: 215
public class PresetListener_SetActive<T> : PresetListener<T>
{
	// Token: 0x06000634 RID: 1588 RVA: 0x0001BCC9 File Offset: 0x00019EC9
	protected override void OnEvent()
	{
		this._target.SetActive(this._value);
	}

	// Token: 0x06000635 RID: 1589 RVA: 0x0001BCDC File Offset: 0x00019EDC
	private void AutoName()
	{
		string text = (this._value ? "Enable" : "Disable");
		if (this._event != null)
		{
			base.gameObject.name = string.Concat(new string[]
			{
				this._event.name,
				"_",
				text,
				"_",
				this._target.name
			});
			return;
		}
		if (this._eventSO != null)
		{
			base.gameObject.name = string.Concat(new string[]
			{
				this._event.name,
				"_",
				text,
				"_",
				this._target.name
			});
		}
	}

	// Token: 0x0400052C RID: 1324
	[Space]
	[SerializeField]
	private GameObject _target;

	// Token: 0x0400052D RID: 1325
	[SerializeField]
	private bool _value;
}
