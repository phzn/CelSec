using System;
using TMPro;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200012D RID: 301
public class Text_FloatSOAsCurrency : MonoBehaviour
{
	// Token: 0x06000812 RID: 2066 RVA: 0x0002236A File Offset: 0x0002056A
	private void OnEnable()
	{
		this._floatSO.OnChange_Register(new Action<float>(this.UpdateText), true);
	}

	// Token: 0x06000813 RID: 2067 RVA: 0x00022384 File Offset: 0x00020584
	private void OnDisable()
	{
		this._floatSO.OnChange_Unregister(new Action<float>(this.UpdateText));
	}

	// Token: 0x06000814 RID: 2068 RVA: 0x000223A0 File Offset: 0x000205A0
	private void UpdateText(float value)
	{
		this._tmText.text = this._prefix + value.RoundToInt().ToString("#,0");
	}

	// Token: 0x040006C4 RID: 1732
	[SerializeField]
	private TextMeshProUGUI _tmText;

	// Token: 0x040006C5 RID: 1733
	[SerializeField]
	private FloatSO _floatSO;

	// Token: 0x040006C6 RID: 1734
	[SerializeField]
	private string _prefix;
}
