using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000DB RID: 219
public class Puzzle_ClothingPercentageCheck : MonoBehaviour
{
	// Token: 0x06000644 RID: 1604 RVA: 0x0001BF88 File Offset: 0x0001A188
	public void Execute()
	{
		bool flag = false;
		Puzzle_ClothingPercentageCheck.Type type = this._type;
		if (type != Puzzle_ClothingPercentageCheck.Type.MoreThanOrEquals)
		{
			if (type == Puzzle_ClothingPercentageCheck.Type.BelowThanOrEquals)
			{
				flag = this._playerClothingPercentage.value <= this._threshold;
			}
		}
		else
		{
			flag = this._playerClothingPercentage.value >= this._threshold;
		}
		if (flag)
		{
			Event<Void> onCorrect = this._OnCorrect;
			if (onCorrect == null)
			{
				return;
			}
			onCorrect.Invoke();
			return;
		}
		else
		{
			Event<Void> onIncorrect = this._OnIncorrect;
			if (onIncorrect == null)
			{
				return;
			}
			onIncorrect.Invoke();
			return;
		}
	}

	// Token: 0x04000539 RID: 1337
	[SerializeField]
	private FloatSO _playerClothingPercentage;

	// Token: 0x0400053A RID: 1338
	[SerializeField]
	private float _threshold = 1f;

	// Token: 0x0400053B RID: 1339
	[SerializeField]
	private Puzzle_ClothingPercentageCheck.Type _type;

	// Token: 0x0400053C RID: 1340
	[SerializeField]
	private Event<Void> _OnCorrect;

	// Token: 0x0400053D RID: 1341
	[SerializeField]
	private Event<Void> _OnIncorrect;

	// Token: 0x02000222 RID: 546
	public enum Type
	{
		// Token: 0x04000ADE RID: 2782
		MoreThanOrEquals,
		// Token: 0x04000ADF RID: 2783
		BelowThanOrEquals
	}
}
