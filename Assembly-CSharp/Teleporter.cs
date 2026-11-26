using System;
using System.Collections.Generic;
using System.Linq;
using MEC;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000129 RID: 297
public class Teleporter : MonoBehaviour
{
	// Token: 0x060007F5 RID: 2037 RVA: 0x00021F44 File Offset: 0x00020144
	public void Teleport()
	{
		if (this._destination == null || !this._destination.gameObject.activeInHierarchy)
		{
			Debug.LogError("Destination is not assigned or inactive!", this);
			return;
		}
		Timing.RunCoroutine(this.DoTeleport().CancelWith(base.gameObject));
	}

	// Token: 0x060007F6 RID: 2038 RVA: 0x00021F94 File Offset: 0x00020194
	private IEnumerator<float> DoTeleport()
	{
		Event<Void> onTeleportStart = this._onTeleportStart;
		if (onTeleportStart != null)
		{
			onTeleportStart.Invoke();
		}
		this._playerIsTeleporting.value = true;
		Entity player = Object.FindObjectsOfType<Entity>().FirstOrDefault<Entity>(delegate(Entity x)
		{
			StringSO id = x.id;
			return ((id != null) ? id.value : null) == "Player";
		});
		if (player == null)
		{
			Debug.LogError("Player Entity not found for teleportation!", this);
			Event<Void> onTeleportEnd = this._onTeleportEnd;
			if (onTeleportEnd != null)
			{
				onTeleportEnd.Invoke();
			}
			yield break;
		}
		if (this._teleportDelay > 0f)
		{
			yield return Timing.WaitForSeconds(this._teleportDelay);
		}
		player.transform.position = this._destination.position;
		Event<Void> onTeleportEnd2 = this._onTeleportEnd;
		if (onTeleportEnd2 != null)
		{
			onTeleportEnd2.Invoke();
		}
		this._playerIsTeleporting.value = false;
		yield break;
	}

	// Token: 0x040006B2 RID: 1714
	[SerializeField]
	private float _teleportDelay = 0.5f;

	// Token: 0x040006B3 RID: 1715
	[SerializeField]
	private Transform _destination;

	// Token: 0x040006B4 RID: 1716
	[SerializeField]
	private Event<Void> _onTeleportStart;

	// Token: 0x040006B5 RID: 1717
	[SerializeField]
	private Event<Void> _onTeleportEnd;

	// Token: 0x040006B6 RID: 1718
	[SerializeField]
	private BoolSO _playerIsTeleporting;
}
