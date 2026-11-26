using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200017E RID: 382
[RequireComponent(typeof(Image))]
public class UI_PersistentPickupables : MonoBehaviour
{
	// Token: 0x1700017D RID: 381
	// (get) Token: 0x060009F6 RID: 2550 RVA: 0x00029847 File Offset: 0x00027A47
	private string id
	{
		get
		{
			return "PickedUp_" + base.gameObject.name;
		}
	}

	// Token: 0x060009F7 RID: 2551 RVA: 0x0002985E File Offset: 0x00027A5E
	private void OnEnable()
	{
		this.UpdateAppearance();
	}

	// Token: 0x060009F8 RID: 2552 RVA: 0x00029866 File Offset: 0x00027A66
	public void adjajdadwja()
	{
		this._image = base.GetComponent<Image>();
	}

	// Token: 0x060009F9 RID: 2553 RVA: 0x00029874 File Offset: 0x00027A74
	public void UpdateAppearance()
	{
		if (this._save == null)
		{
			Debug.LogWarning("[UIPickupColorStatus] SaveSO is missing on object: " + base.gameObject.name);
			return;
		}
		if (this._save.HasKey(this.id))
		{
			this._image.color = this._collectedColor;
			if (this._showDebugLogs)
			{
				Debug.Log("Player owns " + this.id, base.gameObject);
				return;
			}
		}
		else
		{
			this._image.color = this._missingColor;
		}
	}

	// Token: 0x04000884 RID: 2180
	[SerializeField]
	private SaveSO _save;

	// Token: 0x04000885 RID: 2181
	[SerializeField]
	private Image _image;

	// Token: 0x04000886 RID: 2182
	[SerializeField]
	private bool _showDebugLogs;

	// Token: 0x04000887 RID: 2183
	private Color _collectedColor = new Color(1f, 1f, 1f, 0.55f);

	// Token: 0x04000888 RID: 2184
	private Color _missingColor = new Color(1f, 1f, 1f, 0.1f);
}
