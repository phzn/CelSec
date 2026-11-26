using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000F7 RID: 247
public class SetActiveIfFloatAboveZero : MonoBehaviour
{
	// Token: 0x060006E9 RID: 1769 RVA: 0x0001EE9E File Offset: 0x0001D09E
	private void OnEnable()
	{
		this._floatSO.OnChange_Register(new Action<float>(this.UpdateTarget), true);
	}

	// Token: 0x060006EA RID: 1770 RVA: 0x0001EEB8 File Offset: 0x0001D0B8
	private void OnDisable()
	{
		this._floatSO.OnChange_Unregister(new Action<float>(this.UpdateTarget));
	}

	// Token: 0x060006EB RID: 1771 RVA: 0x0001EED1 File Offset: 0x0001D0D1
	private void UpdateTarget(float _)
	{
		this._target.SetActive(this._floatSO.value > 0f);
	}

	// Token: 0x040005E5 RID: 1509
	[SerializeField]
	private FloatSO _floatSO;

	// Token: 0x040005E6 RID: 1510
	[SerializeField]
	private GameObject _target;
}
