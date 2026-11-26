using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Nanachine
{
	// Token: 0x0200019C RID: 412
	public class Condition_ANY_ALL : Condition
	{
		// Token: 0x06000A9E RID: 2718 RVA: 0x0002C1FF File Offset: 0x0002A3FF
		private void OnValidate()
		{
			this.GetConditionsFromChildren();
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x0002C208 File Offset: 0x0002A408
		public override bool Check()
		{
			Condition_ANY_ALL.Operator @operator = this._operator;
			bool flag;
			if (@operator != Condition_ANY_ALL.Operator.ALL)
			{
				if (@operator != Condition_ANY_ALL.Operator.ANY)
				{
					throw new NotImplementedException();
				}
				flag = this._conditions.Any<Condition>((Condition condition) => condition.Check());
			}
			else
			{
				flag = this._conditions.All<Condition>((Condition condition) => condition.Check());
			}
			return flag;
		}

		// Token: 0x06000AA0 RID: 2720 RVA: 0x0002C288 File Offset: 0x0002A488
		private void GetConditionsFromChildren()
		{
			if (this._conditions == null)
			{
				this._conditions = new List<Condition>();
			}
			this._conditions.Clear();
			using (IEnumerator enumerator = base.transform.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Condition condition;
					if (((Transform)enumerator.Current).TryGetComponent<Condition>(out condition))
					{
						this._conditions.Add(condition);
					}
				}
			}
		}

		// Token: 0x04000957 RID: 2391
		[SerializeField]
		private List<Condition> _conditions;

		// Token: 0x04000958 RID: 2392
		[SerializeField]
		private Condition_ANY_ALL.Operator _operator;

		// Token: 0x02000299 RID: 665
		[Serializable]
		public enum Operator
		{
			// Token: 0x04000C14 RID: 3092
			ALL,
			// Token: 0x04000C15 RID: 3093
			ANY
		}
	}
}
