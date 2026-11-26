using System;
using UnityEngine;

// Token: 0x020000D2 RID: 210
public class PositionLocker : MonoBehaviour
{
	// Token: 0x0600061B RID: 1563 RVA: 0x0001B760 File Offset: 0x00019960
	private void OnValidate()
	{
		this.SetPosition();
	}

	// Token: 0x0600061C RID: 1564 RVA: 0x0001B768 File Offset: 0x00019968
	private void Update()
	{
		this.SetPosition();
	}

	// Token: 0x0600061D RID: 1565 RVA: 0x0001B770 File Offset: 0x00019970
	private void SetPosition()
	{
		Vector3 vector = (this._local ? base.transform.localPosition : base.transform.position);
		if (this.x)
		{
			vector.x = this._xPos;
		}
		if (this.y)
		{
			vector.y = this._yPos;
		}
		if (this.z)
		{
			vector.z = this._zPos;
		}
		if (this._local)
		{
			base.transform.localPosition = vector;
			return;
		}
		base.transform.position = vector;
	}

	// Token: 0x04000512 RID: 1298
	[SerializeField]
	private bool x;

	// Token: 0x04000513 RID: 1299
	[SerializeField]
	private bool y;

	// Token: 0x04000514 RID: 1300
	[SerializeField]
	private bool z;

	// Token: 0x04000515 RID: 1301
	[SerializeField]
	private float _xPos;

	// Token: 0x04000516 RID: 1302
	[SerializeField]
	private float _yPos;

	// Token: 0x04000517 RID: 1303
	[SerializeField]
	private float _zPos;

	// Token: 0x04000518 RID: 1304
	[SerializeField]
	private bool _local;
}
