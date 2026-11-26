using System;
using UnityEngine;

// Token: 0x02000177 RID: 375
public class SpawnMultipleInRandomRangeAroundPoint : MonoBehaviour
{
	// Token: 0x060009CD RID: 2509 RVA: 0x00028274 File Offset: 0x00026474
	public void Invoke()
	{
		GameObjectUtils.SpawnMultipleInRandomRangeAroundPoint(this._prefab, this._point, this._range, this._amount);
	}

	// Token: 0x0400086B RID: 2155
	[SerializeField]
	private GameObject _prefab;

	// Token: 0x0400086C RID: 2156
	[SerializeField]
	private Transform _point;

	// Token: 0x0400086D RID: 2157
	[SerializeField]
	private Vector2 _range;

	// Token: 0x0400086E RID: 2158
	[SerializeField]
	private int _amount;
}
