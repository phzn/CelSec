using System;
using TMPro;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200012C RID: 300
public class Text_FloatSO : MonoBehaviour
{
	// Token: 0x0600080C RID: 2060 RVA: 0x000222E2 File Offset: 0x000204E2
	private void OnValidate()
	{
		if (this._tmText == null)
		{
			this._tmText = base.GetComponent<TextMeshProUGUI>();
		}
	}

	// Token: 0x0600080D RID: 2061 RVA: 0x000222FE File Offset: 0x000204FE
	private void Reset()
	{
		this.OnValidate();
	}

	// Token: 0x0600080E RID: 2062 RVA: 0x00022306 File Offset: 0x00020506
	private void OnEnable()
	{
		this._float.OnChange_Register(new Action<float>(this.UpdateText), true);
	}

	// Token: 0x0600080F RID: 2063 RVA: 0x00022320 File Offset: 0x00020520
	private void OnDisable()
	{
		this._float.OnChange_Unregister(new Action<float>(this.UpdateText));
	}

	// Token: 0x06000810 RID: 2064 RVA: 0x00022339 File Offset: 0x00020539
	private void UpdateText(float newValue)
	{
		this._tmText.text = string.Format(this._content, newValue);
	}

	// Token: 0x040006C1 RID: 1729
	[SerializeField]
	private FloatRef _float;

	// Token: 0x040006C2 RID: 1730
	[SerializeField]
	private TextMeshProUGUI _tmText;

	// Token: 0x040006C3 RID: 1731
	[SerializeField]
	private string _content = "{0}";
}
