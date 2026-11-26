using System;
using System.Collections.Generic;
using System.Linq;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000A0 RID: 160
public class InteractComponent : MonoBehaviour, ILoggable
{
	// Token: 0x170000BB RID: 187
	// (get) Token: 0x060004BB RID: 1211 RVA: 0x00016467 File Offset: 0x00014667
	// (set) Token: 0x060004BC RID: 1212 RVA: 0x0001646F File Offset: 0x0001466F
	public bool debugMessages { get; private set; }

	// Token: 0x060004BD RID: 1213 RVA: 0x00016478 File Offset: 0x00014678
	private void Update()
	{
		if (this._currentGameState.value != GameState.Running)
		{
			this.Log(string.Format("GameState is {0}. InteractComponent is disabled.", this._currentGameState.value), "Update");
			return;
		}
		if (this._blockers.Any<BoolSO>((BoolSO x) => x.value))
		{
			this.Log("Blocker is active. Unfocus all interactables.", "Update");
			if (this._previousClosestInteractable != null)
			{
				this.Log("Unfocus due to blocker: " + this._previousClosestInteractable.name, "Update");
				this._previousClosestInteractable.Unfocus();
				this._previousClosestInteractable = null;
			}
			return;
		}
		this._allInteractables.RemoveAll((Interactable x) => x.gameObject == null);
		Interactable interactable = this._allInteractables.OrderBy<Interactable, float>((Interactable x) => x.To(this).sqrMagnitude).FirstOrDefault<Interactable>((Interactable x) => this.IsInRangeOf(x, this._interactionRange));
		this.Log("closestInteractable: " + ((interactable != null) ? interactable.name : null), "Update");
		if (this._previousClosestInteractable != interactable)
		{
			if (this._previousClosestInteractable != null)
			{
				this.Log("Unfocus: " + this._previousClosestInteractable.name, "Update");
				this._previousClosestInteractable.Unfocus();
			}
			if (interactable != null)
			{
				this.Log("Focus: " + interactable.name, "Update");
				interactable.Focus();
			}
		}
		if (interactable != null)
		{
			this.Log("Interact: " + interactable.name, "Update");
			if (this._input.interact)
			{
				interactable.Interact(base.transform.root.gameObject, this._interactionTimeMultiplier.finalValue);
			}
			else if (this._input.interactHold && interactable.canStartInteractionByHolding && !interactable.isInteracting)
			{
				interactable.Interact(base.transform.root.gameObject, this._interactionTimeMultiplier.finalValue);
			}
			if (!this._input.interactHold)
			{
				interactable.StopInteracting();
			}
		}
		this._previousClosestInteractable = interactable;
	}

	// Token: 0x040003F6 RID: 1014
	[SerializeField]
	private float _interactionRange = 2f;

	// Token: 0x040003F7 RID: 1015
	[SerializeField]
	private List<BoolSO> _blockers;

	// Token: 0x040003F8 RID: 1016
	[SerializeField]
	private RuntimeListSO<Interactable> _allInteractables;

	// Token: 0x040003F9 RID: 1017
	[SerializeField]
	private InputSO _input;

	// Token: 0x040003FA RID: 1018
	[SerializeField]
	private EnumSO<GameState> _currentGameState;

	// Token: 0x040003FB RID: 1019
	[SerializeField]
	private Attribute _interactionTimeMultiplier;

	// Token: 0x040003FC RID: 1020
	private Interactable _previousClosestInteractable;
}
