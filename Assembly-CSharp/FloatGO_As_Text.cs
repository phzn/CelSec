using System;
using TMPro;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000074 RID: 116
public class FloatGO_As_Text : MonoBehaviour
{
	// Token: 0x0600038F RID: 911 RVA: 0x00011B5F File Offset: 0x0000FD5F
	private void OnEnable()
	{
		this._target.OnChange_Register(new Action<float>(this.UpdateText), true);
	}

	// Token: 0x06000390 RID: 912 RVA: 0x00011B79 File Offset: 0x0000FD79
	private void OnDisable()
	{
		this._target.OnChange_Unregister(new Action<float>(this.UpdateText));
	}

	// Token: 0x06000391 RID: 913 RVA: 0x00011B92 File Offset: 0x0000FD92
	private void UpdateText(float newValue)
	{
		this._tmText.text = newValue.ToString("F" + this._decimalCount.ToString());
	}

	// Token: 0x04000323 RID: 803
	[SerializeField]
	private TextMeshProUGUI _tmText;

	// Token: 0x04000324 RID: 804
	[SerializeField]
	private FloatGO _target;

	// Token: 0x04000325 RID: 805
	[SerializeField]
	private int _decimalCount = 1;
}
