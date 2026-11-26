using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000AA RID: 170
public class LookAt2D : MonoBehaviour
{
	// Token: 0x060004F0 RID: 1264 RVA: 0x00016BA8 File Offset: 0x00014DA8
	private void LateUpdate()
	{
		if (!this._flip.value)
		{
			base.transform.right = -base.transform.To(this._target);
			return;
		}
		base.transform.right = base.transform.To(this._target);
	}

	// Token: 0x04000417 RID: 1047
	[SerializeField]
	private Transform _target;

	// Token: 0x04000418 RID: 1048
	[SerializeField]
	private BoolRef _flip;
}
