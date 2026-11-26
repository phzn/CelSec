using System;
using UnityEngine;
using WorkflowSO;

namespace Nanachine
{
	// Token: 0x0200019E RID: 414
	public class Condition_FloatComparison : Condition
	{
		// Token: 0x06000AA5 RID: 2725 RVA: 0x0002C3C0 File Offset: 0x0002A5C0
		public override bool Check()
		{
			bool flag;
			switch (this._operator)
			{
			case Operator.Equal:
				flag = this._value1.value == this._value2.value;
				break;
			case Operator.NotEqual:
				flag = this._value1.value != this._value2.value;
				break;
			case Operator.GreaterThan:
				flag = this._value1.value > this._value2.value;
				break;
			case Operator.LessThan:
				flag = this._value1.value < this._value2.value;
				break;
			case Operator.GreaterOrEqual:
				flag = this._value1.value >= this._value2.value;
				break;
			case Operator.LessOrEqual:
				flag = this._value1.value <= this._value2.value;
				break;
			default:
				throw new ArgumentException(string.Format("Invalid Operator: {0}", this._operator));
			}
			return flag;
		}

		// Token: 0x0400095C RID: 2396
		[SerializeField]
		private FloatRef _value1;

		// Token: 0x0400095D RID: 2397
		[SerializeField]
		private Operator _operator;

		// Token: 0x0400095E RID: 2398
		[SerializeField]
		private FloatRef _value2;
	}
}
