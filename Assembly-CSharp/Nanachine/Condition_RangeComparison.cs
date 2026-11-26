using System;
using UnityEngine;
using WorkflowSO;

namespace Nanachine
{
	// Token: 0x020001A0 RID: 416
	public class Condition_RangeComparison : Condition
	{
		// Token: 0x06000AA9 RID: 2729 RVA: 0x0002C4E0 File Offset: 0x0002A6E0
		public override bool Check()
		{
			if (this._operator != Condition_RangeComparison.Operator.Within)
			{
				return !this._to.IsInRangeOf(this._from.value, this._range.value);
			}
			return this._to.IsInRangeOf(this._from.value, this._range.value);
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x0002C53C File Offset: 0x0002A73C
		private void OnDrawGizmosSelected()
		{
			if (this._from == null || this._range == null)
			{
				return;
			}
			Gizmos.color = new Color(0f, 1f, 0f, 1f);
			Gizmos.DrawWireSphere(this._to.transform.position, this._range.value);
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x0002C59E File Offset: 0x0002A79E
		private void Reset()
		{
			this._to = base.transform;
		}

		// Token: 0x0400095F RID: 2399
		[SerializeField]
		private Vector2SO _from;

		// Token: 0x04000960 RID: 2400
		[SerializeField]
		private Transform _to;

		// Token: 0x04000961 RID: 2401
		[SerializeField]
		private Condition_RangeComparison.Operator _operator;

		// Token: 0x04000962 RID: 2402
		[SerializeField]
		private FloatRef _range;

		// Token: 0x0200029C RID: 668
		[Serializable]
		public enum Operator
		{
			// Token: 0x04000C1D RID: 3101
			Within,
			// Token: 0x04000C1E RID: 3102
			Outside
		}
	}
}
