using System;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200011B RID: 283
public class SpriteBrownOutComponent : MonoBehaviour
{
	// Token: 0x0600079E RID: 1950 RVA: 0x00021034 File Offset: 0x0001F234
	public void StartFade()
	{
		using (List<SpriteRenderer>.Enumerator enumerator = this._targets.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SpriteRenderer target = enumerator.Current;
				target.gameObject.SetActive(true);
				SpriteRenderer target2 = target;
				Color brownoutColor = this._brownoutColor;
				float? num = new float?(target.color.a);
				target2.DOColor(brownoutColor.Copy(null, null, null, num), this._brownOutDuration.value).SetEase(Ease.Linear);
				target.DOFade(0f, this._fadeOutDuration.value).SetEase(Ease.Linear).SetDelay(this._fadeOutDelay.value)
					.OnComplete(delegate
					{
						Object.Destroy(target.gameObject);
					});
			}
		}
	}

	// Token: 0x04000676 RID: 1654
	[SerializeField]
	private FloatRef _brownOutDuration;

	// Token: 0x04000677 RID: 1655
	[SerializeField]
	private FloatRef _fadeOutDuration;

	// Token: 0x04000678 RID: 1656
	[SerializeField]
	private FloatRef _fadeOutDelay;

	// Token: 0x04000679 RID: 1657
	[SerializeField]
	private Color _brownoutColor;

	// Token: 0x0400067A RID: 1658
	[SerializeField]
	private List<SpriteRenderer> _targets;
}
