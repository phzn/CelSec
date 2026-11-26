using System;
using TMPro;
using UnityEngine;

// Token: 0x02000181 RID: 385
public class AdjustTimeScale : MonoBehaviour
{
	// Token: 0x060009FF RID: 2559 RVA: 0x00029A77 File Offset: 0x00027C77
	private void Start()
	{
		this.textMesh = base.GetComponent<TextMeshProUGUI>();
	}

	// Token: 0x06000A00 RID: 2560 RVA: 0x00029A88 File Offset: 0x00027C88
	private void Update()
	{
		if (Input.GetAxis("Mouse ScrollWheel") > 0f)
		{
			if (Time.timeScale < 1f)
			{
				Time.timeScale += 0.1f;
			}
			Time.fixedDeltaTime = 0.02f * Time.timeScale;
			if (this.textMesh != null)
			{
				this.textMesh.text = "Time Scale : " + Math.Round((double)Time.timeScale, 2).ToString();
				return;
			}
		}
		else if (Input.GetAxis("Mouse ScrollWheel") < 0f)
		{
			if (Time.timeScale >= 0.2f)
			{
				Time.timeScale -= 0.1f;
			}
			Time.fixedDeltaTime = 0.02f * Time.timeScale;
			if (this.textMesh != null)
			{
				this.textMesh.text = "Time Scale : " + Math.Round((double)Time.timeScale, 2).ToString();
			}
		}
	}

	// Token: 0x06000A01 RID: 2561 RVA: 0x00029B81 File Offset: 0x00027D81
	private void OnApplicationQuit()
	{
		Time.timeScale = 1f;
		Time.fixedDeltaTime = 0.02f;
	}

	// Token: 0x04000894 RID: 2196
	private TextMeshProUGUI textMesh;
}
