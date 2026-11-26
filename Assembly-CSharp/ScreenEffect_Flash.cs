using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020000F1 RID: 241
public class ScreenEffect_Flash : MonoBehaviour
{
	// Token: 0x060006CC RID: 1740 RVA: 0x0001E760 File Offset: 0x0001C960
	private void DebugFlash(float duration = 1f)
	{
		this.Flash(duration, Color.white);
	}

	// Token: 0x060006CD RID: 1741 RVA: 0x0001E770 File Offset: 0x0001C970
	public void Flash(float duration, Color color)
	{
		Image flashImage = Object.Instantiate<GameObject>(this._flashImagePrefab, this._canvasTransform).GetComponent<Image>();
		flashImage.color = color;
		flashImage.DOFade(0f, duration).From(1f, true, false).SetEase(this._ease)
			.OnComplete(delegate
			{
				flashImage.Destroy();
			});
	}

	// Token: 0x040005C8 RID: 1480
	[SerializeField]
	private Ease _ease = Ease.Linear;

	// Token: 0x040005C9 RID: 1481
	[SerializeField]
	private GameObject _flashImagePrefab;

	// Token: 0x040005CA RID: 1482
	[SerializeField]
	private Transform _canvasTransform;
}
