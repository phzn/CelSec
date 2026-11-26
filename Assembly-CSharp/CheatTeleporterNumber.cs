using System;
using TMPro;
using UnityEngine;

// Token: 0x0200002E RID: 46
public class CheatTeleporterNumber : MonoBehaviour
{
	// Token: 0x1700001D RID: 29
	// (get) Token: 0x0600010E RID: 270 RVA: 0x00006C20 File Offset: 0x00004E20
	// (set) Token: 0x0600010F RID: 271 RVA: 0x00006C28 File Offset: 0x00004E28
	public int number
	{
		get
		{
			return this._number;
		}
		set
		{
			this._number = value;
			this.Apply();
		}
	}

	// Token: 0x06000110 RID: 272 RVA: 0x00006C37 File Offset: 0x00004E37
	private void Awake()
	{
		this.Apply();
	}

	// Token: 0x06000111 RID: 273 RVA: 0x00006C3F File Offset: 0x00004E3F
	private void OnEnable()
	{
		this.Apply();
	}

	// Token: 0x06000112 RID: 274 RVA: 0x00006C47 File Offset: 0x00004E47
	private void OnValidate()
	{
		this.Apply();
	}

	// Token: 0x06000113 RID: 275 RVA: 0x00006C4F File Offset: 0x00004E4F
	private void Apply()
	{
		if (this._label != null)
		{
			this._label.text = this._number.ToString();
		}
	}

	// Token: 0x04000148 RID: 328
	[SerializeField]
	[Tooltip("Number shown above this teleporter.")]
	private int _number = 1;

	// Token: 0x04000149 RID: 329
	[SerializeField]
	[Tooltip("World-space label that renders the number.")]
	private TMP_Text _label;
}
