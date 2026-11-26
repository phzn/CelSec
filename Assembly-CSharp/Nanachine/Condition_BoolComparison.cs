using System;
using Sirenix.OdinInspector;
using UnityEngine;
using WorkflowSO;

namespace Nanachine
{
	// Token: 0x0200019D RID: 413
	public class Condition_BoolComparison : Condition, ISelfValidator
	{
		// Token: 0x06000AA2 RID: 2722 RVA: 0x0002C314 File Offset: 0x0002A514
		public override bool Check()
		{
			Condition_BoolComparison.Operator @operator = this._operator;
			bool flag;
			if (@operator != Condition_BoolComparison.Operator.IsTrue)
			{
				if (@operator != Condition_BoolComparison.Operator.IsFalse)
				{
					throw new ArgumentException(string.Format("Invalid Operator: {0}", this._operator));
				}
				BoolSO valueSO = this._valueSO;
				flag = !((valueSO != null) ? valueSO.value : this._valueGO.value);
			}
			else
			{
				BoolSO valueSO2 = this._valueSO;
				flag = ((valueSO2 != null) ? valueSO2.value : this._valueGO.value);
			}
			return flag;
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x0002C38E File Offset: 0x0002A58E
		public void Validate(SelfValidationResult result)
		{
			if (this._valueSO == null && this._valueGO == null)
			{
				result.AddError("Either _valueSO or _valueGO must be set");
			}
		}

		// Token: 0x04000959 RID: 2393
		[SerializeField]
		private BoolSO _valueSO;

		// Token: 0x0400095A RID: 2394
		[SerializeField]
		private BoolGO _valueGO;

		// Token: 0x0400095B RID: 2395
		[Space]
		[SerializeField]
		private Condition_BoolComparison.Operator _operator;

		// Token: 0x0200029B RID: 667
		[Serializable]
		public enum Operator
		{
			// Token: 0x04000C1A RID: 3098
			IsTrue,
			// Token: 0x04000C1B RID: 3099
			IsFalse
		}
	}
}
