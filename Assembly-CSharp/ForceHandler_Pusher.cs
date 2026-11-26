using System;
using UnityEngine;

// Token: 0x02000160 RID: 352
public class ForceHandler_Pusher : MonoBehaviour
{
	// Token: 0x0600096D RID: 2413 RVA: 0x000266F0 File Offset: 0x000248F0
	private void OnTriggerEnter2D(Collider2D collision)
	{
		Entity entity;
		ForceHandler forceHandler;
		if (collision.TryGetEntity(out entity) && entity.TryGet<ForceHandler>(out forceHandler))
		{
			forceHandler.RegisterForce(this._force);
		}
	}

	// Token: 0x0600096E RID: 2414 RVA: 0x00026720 File Offset: 0x00024920
	private void OnTriggerExit2D(Collider2D collision)
	{
		Entity entity;
		ForceHandler forceHandler;
		if (collision.TryGetEntity(out entity) && entity.TryGet<ForceHandler>(out forceHandler))
		{
			forceHandler.UnregisterForce(this._force);
		}
	}

	// Token: 0x040007E7 RID: 2023
	[SerializeField]
	private Force _force;
}
