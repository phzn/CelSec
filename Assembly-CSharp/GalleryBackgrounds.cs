using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000079 RID: 121
public class GalleryBackgrounds : MonoBehaviour
{
	// Token: 0x060003B3 RID: 947 RVA: 0x000127C4 File Offset: 0x000109C4
	public void CycleBackground()
	{
		this._backgrounds[this._currentBackground].SetActive(false);
		this._currentBackground++;
		if (this._currentBackground >= this._backgrounds.Count)
		{
			this._currentBackground = 0;
		}
		this._backgrounds[this._currentBackground].SetActive(true);
	}

	// Token: 0x0400033C RID: 828
	[SerializeField]
	private List<GameObject> _backgrounds;

	// Token: 0x0400033D RID: 829
	private int _currentBackground;
}
