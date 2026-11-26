using System;
using System.Collections.Generic;
using System.Linq;
using MEC;
using QuickLog;
using Sirenix.OdinInspector;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000051 RID: 81
public class DeathPitHazard : MonoBehaviour, ILoggable
{
	// Token: 0x17000055 RID: 85
	// (get) Token: 0x06000276 RID: 630 RVA: 0x0000DCAC File Offset: 0x0000BEAC
	// (set) Token: 0x06000277 RID: 631 RVA: 0x0000DCB4 File Offset: 0x0000BEB4
	public bool debugMessages { get; private set; }

	// Token: 0x06000278 RID: 632 RVA: 0x0000DCBD File Offset: 0x0000BEBD
	private void Awake()
	{
		this._activeDestination = this._destinations.First<Transform>();
	}

	// Token: 0x06000279 RID: 633 RVA: 0x0000DCD0 File Offset: 0x0000BED0
	public void Teleport()
	{
		Timing.RunCoroutine(this.DoTeleport().CancelWith(base.gameObject));
	}

	// Token: 0x0600027A RID: 634 RVA: 0x0000DCEC File Offset: 0x0000BEEC
	public void SetActiveDestination(Transform newDestination)
	{
		if (!this._destinations.Contains(newDestination))
		{
			throw new ArgumentException("The provided destination " + newDestination.name + " is not part of the registered destinations.");
		}
		this._activeDestination = newDestination;
		this.Log(newDestination.name, "SetActiveDestination");
	}

	// Token: 0x0600027B RID: 635 RVA: 0x0000DD3A File Offset: 0x0000BF3A
	private IEnumerator<float> DoTeleport()
	{
		Event<Void> onTeleportStart = this._onTeleportStart;
		if (onTeleportStart != null)
		{
			onTeleportStart.Invoke();
		}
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
		player.transform.position = this._activeDestination.position;
		Event<Void> onTeleportEnd2 = this._onTeleportEnd;
		if (onTeleportEnd2 != null)
		{
			onTeleportEnd2.Invoke();
		}
		yield break;
	}

	// Token: 0x04000239 RID: 569
	[SerializeField]
	private float _teleportDelay = 0.5f;

	// Token: 0x0400023A RID: 570
	[SerializeField]
	[RequiredListLength(MinLength = 1, PrefabKind = PrefabKind.InstanceInScene)]
	private List<Transform> _destinations;

	// Token: 0x0400023B RID: 571
	[SerializeField]
	private Event<Void> _onTeleportStart;

	// Token: 0x0400023C RID: 572
	[SerializeField]
	private Event<Void> _onTeleportEnd;

	// Token: 0x0400023E RID: 574
	private Transform _activeDestination;
}
