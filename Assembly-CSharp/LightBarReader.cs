using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

// Token: 0x02000165 RID: 357
public class LightBarReader : MonoBehaviour
{
	// Token: 0x0600098A RID: 2442 RVA: 0x0002709B File Offset: 0x0002529B
	private void Update()
	{
		if (this._globalLight == null || this._fillImage == null)
		{
			return;
		}
		this._fillImage.fillAmount = this._globalLight.intensity;
	}

	// Token: 0x04000814 RID: 2068
	[Tooltip("Drag the Global Light GameObject here")]
	[SerializeField]
	private Light2D _globalLight;

	// Token: 0x04000815 RID: 2069
	[Tooltip("Drag your ProgressBar_Fill Image here")]
	[SerializeField]
	private Image _fillImage;
}
