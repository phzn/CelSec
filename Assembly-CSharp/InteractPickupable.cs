using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000A1 RID: 161
public class InteractPickupable : MonoBehaviour
{
	// Token: 0x170000BC RID: 188
	// (get) Token: 0x060004C1 RID: 1217 RVA: 0x00016707 File Offset: 0x00014907
	private string id
	{
		get
		{
			return "PickedUp_" + this._id.value;
		}
	}

	// Token: 0x060004C2 RID: 1218 RVA: 0x0001671E File Offset: 0x0001491E
	private void Awake()
	{
		if (this._save.HasKey(this.id) && this._destroyPermanently)
		{
			Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x060004C3 RID: 1219 RVA: 0x00016746 File Offset: 0x00014946
	public void HandlePickup()
	{
		if (this._destroyOnPickup)
		{
			Object.Destroy(base.gameObject);
			if (this._destroyPermanently)
			{
				this._save.SetInt(this.id, 1);
			}
		}
	}

	// Token: 0x040003FE RID: 1022
	[SerializeField]
	private bool _destroyOnPickup;

	// Token: 0x040003FF RID: 1023
	[SerializeField]
	private bool _destroyPermanently;

	// Token: 0x04000400 RID: 1024
	[SerializeField]
	private StringRef _id;

	// Token: 0x04000401 RID: 1025
	[SerializeField]
	private SaveSO _save;
}
