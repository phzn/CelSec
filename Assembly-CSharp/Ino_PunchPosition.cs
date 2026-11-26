using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

// Token: 0x02000163 RID: 355
public class Ino_PunchPosition : MonoBehaviour
{
	// Token: 0x06000983 RID: 2435 RVA: 0x00026E34 File Offset: 0x00025034
	public void PunchPosition()
	{
		this._target.DOKill(false);
		Vector3 localPosition = this._target.localPosition;
		DOTween.Sequence().Append(this._target.DOLocalMove(localPosition + this._strength, this._inDuration, false).SetEase(this._punchEase)).Append(this._target.DOLocalMove(localPosition, this._outDuration, false).SetEase(this._returnEase));
	}

	// Token: 0x0400080C RID: 2060
	[SerializeField]
	private Transform _target;

	// Token: 0x0400080D RID: 2061
	[SerializeField]
	private Vector3 _strength = new Vector3(0f, 1f, 0f);

	// Token: 0x0400080E RID: 2062
	[SerializeField]
	private float _inDuration = 0.5f;

	// Token: 0x0400080F RID: 2063
	[SerializeField]
	private float _outDuration = 0.5f;

	// Token: 0x04000810 RID: 2064
	[Tooltip("The ease for the initial punch outwards. 'Out' eases work best.")]
	[SerializeField]
	private Ease _punchEase = Ease.OutExpo;

	// Token: 0x04000811 RID: 2065
	[Tooltip("The ease for the return to the starting position.")]
	[SerializeField]
	private Ease _returnEase = Ease.OutQuad;
}
