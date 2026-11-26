using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000124 RID: 292
public class StatusIndicator : MonoBehaviour
{
	// Token: 0x060007DA RID: 2010 RVA: 0x00021A62 File Offset: 0x0001FC62
	public void SetSprite(Sprite sprite)
	{
		this._iconImage.sprite = sprite;
	}

	// Token: 0x0400069F RID: 1695
	[SerializeField]
	private Image _iconImage;
}
