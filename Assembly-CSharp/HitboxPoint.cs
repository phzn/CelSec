using System;
using UnityEngine;

// Token: 0x02000086 RID: 134
public class HitboxPoint : MonoBehaviour
{
	// Token: 0x170000AB RID: 171
	// (get) Token: 0x0600042D RID: 1069 RVA: 0x00013E77 File Offset: 0x00012077
	// (set) Token: 0x0600042E RID: 1070 RVA: 0x00013E7F File Offset: 0x0001207F
	public float _radius { get; private set; } = 1f;

	// Token: 0x170000AC RID: 172
	// (get) Token: 0x0600042F RID: 1071 RVA: 0x00013E88 File Offset: 0x00012088
	// (set) Token: 0x06000430 RID: 1072 RVA: 0x00013E90 File Offset: 0x00012090
	public Vector2 offset { get; private set; } = Vector2.zero;

	// Token: 0x170000AD RID: 173
	// (get) Token: 0x06000431 RID: 1073 RVA: 0x00013E99 File Offset: 0x00012099
	public Vector2 offsetPosition
	{
		get
		{
			return base.transform.position + this.offset;
		}
	}

	// Token: 0x06000432 RID: 1074 RVA: 0x00013EB6 File Offset: 0x000120B6
	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireSphere(this.offsetPosition, this._radius);
	}
}
