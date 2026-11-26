using System;
using UnityEngine;

// Token: 0x020000D3 RID: 211
[ExecuteInEditMode]
public class PositionZeroLocker : MonoBehaviour
{
	// Token: 0x0600061F RID: 1567 RVA: 0x0001B806 File Offset: 0x00019A06
	private void OnValidate()
	{
		this.SetPosition();
	}

	// Token: 0x06000620 RID: 1568 RVA: 0x0001B80E File Offset: 0x00019A0E
	[ExecuteInEditMode]
	private void Update()
	{
		this.SetPosition();
	}

	// Token: 0x06000621 RID: 1569 RVA: 0x0001B818 File Offset: 0x00019A18
	private void SetPosition()
	{
		Vector3 vector = (this._local ? base.transform.localPosition : base.transform.position);
		if (this.x)
		{
			vector.x = 0f;
		}
		if (this.y)
		{
			vector.y = 0f;
		}
		if (this.z)
		{
			vector.z = 0f;
		}
		if (this._local)
		{
			base.transform.localPosition = vector;
			return;
		}
		base.transform.position = vector;
	}

	// Token: 0x04000519 RID: 1305
	[SerializeField]
	private bool x;

	// Token: 0x0400051A RID: 1306
	[SerializeField]
	private bool y;

	// Token: 0x0400051B RID: 1307
	[SerializeField]
	private bool z;

	// Token: 0x0400051C RID: 1308
	[SerializeField]
	private bool _local = true;
}
