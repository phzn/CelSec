using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using MEC;
using UnityEngine;

// Token: 0x02000172 RID: 370
public class Puzzle_MovingGas : MonoBehaviour
{
	// Token: 0x060009B4 RID: 2484 RVA: 0x00027A66 File Offset: 0x00025C66
	private void Awake()
	{
		this._startPosY = this._gasGO.transform.localPosition.y;
	}

	// Token: 0x060009B5 RID: 2485 RVA: 0x00027A84 File Offset: 0x00025C84
	public void StartPuzzle()
	{
		Puzzle_MovingGas.<>c__DisplayClass7_0 CS$<>8__locals1 = new Puzzle_MovingGas.<>c__DisplayClass7_0();
		CS$<>8__locals1.<>4__this = this;
		Puzzle_MovingGas.<>c__DisplayClass7_0 CS$<>8__locals2 = CS$<>8__locals1;
		Vector3 localPosition = this._gasGO.transform.localPosition;
		float? num = new float?(this._startPosY);
		CS$<>8__locals2.startPosition = localPosition.Copy(null, num, null);
		Puzzle_MovingGas.<>c__DisplayClass7_0 CS$<>8__locals3 = CS$<>8__locals1;
		Vector3 localPosition2 = this._gasGO.transform.localPosition;
		num = new float?(this._targetY);
		CS$<>8__locals3.targetPosition = localPosition2.Copy(null, num, null);
		Timing.CallDelayed(this._startDelay, delegate
		{
			CS$<>8__locals1.<>4__this._gasGO.transform.DOLocalMove(CS$<>8__locals1.targetPosition, CS$<>8__locals1.<>4__this._duration, false).From(CS$<>8__locals1.startPosition, true, false).SetEase(CS$<>8__locals1.<>4__this._ease);
		}, base.gameObject, this.GetHashCode().ToString() + "StartPuzzle", SingletonBehavior.Abort);
	}

	// Token: 0x060009B6 RID: 2486 RVA: 0x00027B4C File Offset: 0x00025D4C
	public void ResetPuzzle()
	{
		this._gasGO.transform.DOKill(false);
		Transform transform = this._gasGO.transform;
		Vector3 localPosition = this._gasGO.transform.localPosition;
		float? num = new float?(this._startPosY);
		transform.localPosition = localPosition.Copy(null, num, null);
	}

	// Token: 0x04000844 RID: 2116
	[SerializeField]
	private GameObject _gasGO;

	// Token: 0x04000845 RID: 2117
	[SerializeField]
	private float _duration = 1f;

	// Token: 0x04000846 RID: 2118
	[SerializeField]
	private float _targetY;

	// Token: 0x04000847 RID: 2119
	[SerializeField]
	private float _startDelay = 0.5f;

	// Token: 0x04000848 RID: 2120
	[SerializeField]
	private Ease _ease = Ease.Linear;

	// Token: 0x04000849 RID: 2121
	private float _startPosY;
}
