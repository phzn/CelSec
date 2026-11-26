using System;
using System.Collections.Generic;
using System.Linq;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200003C RID: 60
[DefaultExecutionOrder(100000)]
[RequireComponent(typeof(Rigidbody2D))]
public class ForceHandler : MonoBehaviour, ILoggable
{
	// Token: 0x17000043 RID: 67
	// (get) Token: 0x060001C7 RID: 455 RVA: 0x00008EE1 File Offset: 0x000070E1
	// (set) Token: 0x060001C8 RID: 456 RVA: 0x00008EE9 File Offset: 0x000070E9
	public bool debugMessages { get; private set; }

	// Token: 0x060001C9 RID: 457 RVA: 0x00008EF2 File Offset: 0x000070F2
	private void OnValidate()
	{
		this._rb = ((this._rb != null) ? this._rb : base.GetComponent<Rigidbody2D>());
	}

	// Token: 0x060001CA RID: 458 RVA: 0x00008F18 File Offset: 0x00007118
	private void FixedUpdate()
	{
		if (this._rb.bodyType == RigidbodyType2D.Dynamic)
		{
			this._rb.velocity = Vector2.zero;
		}
		if (this._stoppers.Any<BoolSO>((BoolSO x) => x.value) || this._rb.isKinematic)
		{
			return;
		}
		foreach (IForce force in this._forces)
		{
			if (this._rb.bodyType == RigidbodyType2D.Dynamic)
			{
				this._rb.velocity += force.velocity;
			}
			this.Log(string.Format("Applying force: {0} with velocity: {1}, velocity is now: {2}", force, force.velocity, this._rb.velocity), "FixedUpdate");
		}
	}

	// Token: 0x060001CB RID: 459 RVA: 0x00009018 File Offset: 0x00007218
	public void RegisterForce(IForce forceToRegister)
	{
		this.Log(string.Format("Registering force: {0}", forceToRegister), "RegisterForce");
		this._forces.Add(forceToRegister);
	}

	// Token: 0x060001CC RID: 460 RVA: 0x0000903C File Offset: 0x0000723C
	public void UnregisterForce(IForce forceToUnregister)
	{
		this.Log(string.Format("Unregistering force: {0}", forceToUnregister), "UnregisterForce");
		this._forces.Remove(forceToUnregister);
	}

	// Token: 0x040001A6 RID: 422
	[SerializeField]
	[HideInInspector]
	private Rigidbody2D _rb;

	// Token: 0x040001A7 RID: 423
	[SerializeField]
	private List<BoolSO> _stoppers;

	// Token: 0x040001A9 RID: 425
	private List<IForce> _forces = new List<IForce>();
}
