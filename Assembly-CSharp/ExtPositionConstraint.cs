using System;
using UnityEngine;

// Token: 0x02000070 RID: 112
public class ExtPositionConstraint : MonoBehaviour
{
	// Token: 0x0600037D RID: 893 RVA: 0x00011787 File Offset: 0x0000F987
	private void OnValidate()
	{
		this.CopyPositionFromTarget();
	}

	// Token: 0x0600037E RID: 894 RVA: 0x00011790 File Offset: 0x0000F990
	private void CopyPositionFromTarget()
	{
		if (this.x)
		{
			Transform transform = base.transform;
			Vector3 position = base.transform.position;
			float? num = new float?(this._target.position.x);
			float? num2 = null;
			float? num3 = num2;
			num2 = null;
			transform.position = position.Copy(num, num3, num2);
		}
		if (this.y)
		{
			Transform transform2 = base.transform;
			Vector3 position2 = base.transform.position;
			float? num2 = new float?(this._target.position.y);
			transform2.position = position2.Copy(null, num2, null);
		}
		if (this.z)
		{
			Transform transform3 = base.transform;
			Vector3 position3 = base.transform.position;
			float? num2 = new float?(this._target.position.z);
			transform3.position = position3.Copy(null, null, num2);
		}
	}

	// Token: 0x04000313 RID: 787
	[SerializeField]
	private bool x;

	// Token: 0x04000314 RID: 788
	[SerializeField]
	private bool y;

	// Token: 0x04000315 RID: 789
	[SerializeField]
	private bool z;

	// Token: 0x04000316 RID: 790
	[SerializeField]
	private Transform _target;
}
