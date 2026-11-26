using System;
using UnityEngine;

// Token: 0x0200016E RID: 366
public class Platform_AppearDisappear : MonoBehaviour
{
	// Token: 0x060009A9 RID: 2473 RVA: 0x000278DD File Offset: 0x00025ADD
	public void SetActive(bool isActive)
	{
		if (isActive)
		{
			this._appear.SetActive(true);
			this._disappear.SetActive(false);
			return;
		}
		this._appear.SetActive(false);
		this._disappear.SetActive(true);
	}

	// Token: 0x04000839 RID: 2105
	[SerializeField]
	private GameObject _appear;

	// Token: 0x0400083A RID: 2106
	[SerializeField]
	private GameObject _disappear;
}
