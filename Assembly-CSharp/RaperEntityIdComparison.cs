using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200015B RID: 347
public class RaperEntityIdComparison : IBoolObject
{
	// Token: 0x17000175 RID: 373
	// (get) Token: 0x0600094D RID: 2381 RVA: 0x000261E0 File Offset: 0x000243E0
	// (set) Token: 0x0600094E RID: 2382 RVA: 0x00026265 File Offset: 0x00024465
	bool IBoolObject.value
	{
		get
		{
			Entity entity = null;
			ReferenceSO<Raper> raper = this._raper;
			if (((raper != null) ? raper.value : null) != null)
			{
				entity = this._raper.value.Entity();
			}
			RaperEntityIdComparison.ComparisonType comparison = this._comparison;
			bool flag;
			if (comparison != RaperEntityIdComparison.ComparisonType.Equals)
			{
				if (comparison != RaperEntityIdComparison.ComparisonType.NotEquals)
				{
					throw new ArgumentOutOfRangeException();
				}
				flag = ((entity != null) ? entity.id : null) != this._id;
			}
			else
			{
				flag = ((entity != null) ? entity.id : null) == this._id;
			}
			return flag;
		}
		set
		{
			throw new NotImplementedException("Immutable");
		}
	}

	// Token: 0x0600094F RID: 2383 RVA: 0x00026271 File Offset: 0x00024471
	public void OnChange_Register(Action<bool> listener, bool invokeOnRegister = false)
	{
		throw new NotImplementedException("Immutable");
	}

	// Token: 0x06000950 RID: 2384 RVA: 0x0002627D File Offset: 0x0002447D
	public void OnChange_Unregister(Action<bool> listener)
	{
		throw new NotImplementedException("Immutable");
	}

	// Token: 0x040007C0 RID: 1984
	[SerializeField]
	private ReferenceSO<Raper> _raper;

	// Token: 0x040007C1 RID: 1985
	[SerializeField]
	private RaperEntityIdComparison.ComparisonType _comparison;

	// Token: 0x040007C2 RID: 1986
	[SerializeField]
	private StringSO _id;

	// Token: 0x0200026B RID: 619
	public enum ComparisonType
	{
		// Token: 0x04000BA3 RID: 2979
		Equals,
		// Token: 0x04000BA4 RID: 2980
		NotEquals
	}
}
