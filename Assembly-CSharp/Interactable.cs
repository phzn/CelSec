using System;
using ExtEvents;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200009E RID: 158
[RequireComponent(typeof(TrackInList<Interactable>))]
public class Interactable : MonoBehaviour, ILoggable
{
	// Token: 0x170000B7 RID: 183
	// (get) Token: 0x060004A8 RID: 1192 RVA: 0x00016152 File Offset: 0x00014352
	// (set) Token: 0x060004A9 RID: 1193 RVA: 0x0001615A File Offset: 0x0001435A
	public bool canStartInteractionByHolding { get; private set; }

	// Token: 0x170000B8 RID: 184
	// (get) Token: 0x060004AA RID: 1194 RVA: 0x00016163 File Offset: 0x00014363
	// (set) Token: 0x060004AB RID: 1195 RVA: 0x0001616B File Offset: 0x0001436B
	public bool debugMessages { get; private set; }

	// Token: 0x170000B9 RID: 185
	// (get) Token: 0x060004AC RID: 1196 RVA: 0x00016174 File Offset: 0x00014374
	// (set) Token: 0x060004AD RID: 1197 RVA: 0x0001617C File Offset: 0x0001437C
	public bool isInteracting { get; private set; }

	// Token: 0x060004AE RID: 1198 RVA: 0x00016188 File Offset: 0x00014388
	private void Update()
	{
		if (this._fillTime.value > 0f)
		{
			this._currentInteractionProgress.value = this._interactionTime / this._fillTime.value;
		}
		else
		{
			this._currentInteractionProgress.value = 0f;
		}
		if (this._interactor == null)
		{
			return;
		}
		if (this.isInteracting)
		{
			this.Log(string.Format("Interacting. {0}/{1}", this._interactionTime, this._fillTime.value), "Update");
			this._interactionTime += Time.deltaTime * this._timeMultiplier;
			if (this._interactionTime >= this._fillTime.value)
			{
				ExtEvent<GameObject> onInterract = this._OnInterract;
				if (onInterract != null)
				{
					onInterract.Invoke(this._interactor);
				}
				this._interactor = null;
				this._interactionTime = 0f;
				this.isInteracting = false;
				return;
			}
		}
		else
		{
			this._interactionTime -= Time.deltaTime;
			if (this._interactionTime <= 0f)
			{
				this._interactor = null;
				this._interactionTime = 0f;
			}
		}
	}

	// Token: 0x060004AF RID: 1199 RVA: 0x000162AE File Offset: 0x000144AE
	public void Focus()
	{
		ExtEvent onFocusGained = this._OnFocusGained;
		if (onFocusGained == null)
		{
			return;
		}
		onFocusGained.Invoke();
	}

	// Token: 0x060004B0 RID: 1200 RVA: 0x000162C0 File Offset: 0x000144C0
	public void Unfocus()
	{
		ExtEvent onFocusLost = this._OnFocusLost;
		if (onFocusLost != null)
		{
			onFocusLost.Invoke();
		}
		if (this._interactor != null)
		{
			this.StopInteracting();
		}
	}

	// Token: 0x060004B1 RID: 1201 RVA: 0x000162E8 File Offset: 0x000144E8
	public void Interact(GameObject source, float timeMultiplier = 1f)
	{
		this._currentInteractionProgress.value = 0f;
		this._timeMultiplier = timeMultiplier;
		if (this._fillTime.value > 0f)
		{
			this._interactor = source;
			this.isInteracting = true;
			ExtEvent<GameObject> onInterractStart = this._OnInterractStart;
			if (onInterractStart == null)
			{
				return;
			}
			onInterractStart.Invoke(source);
			return;
		}
		else
		{
			ExtEvent<GameObject> onInterract = this._OnInterract;
			if (onInterract == null)
			{
				return;
			}
			onInterract.Invoke(source);
			return;
		}
	}

	// Token: 0x060004B2 RID: 1202 RVA: 0x0001634F File Offset: 0x0001454F
	public void StopInteracting()
	{
		ExtEvent onInterractStop = this._OnInterractStop;
		if (onInterractStop != null)
		{
			onInterractStop.Invoke();
		}
		this.isInteracting = false;
	}

	// Token: 0x060004B3 RID: 1203 RVA: 0x00016369 File Offset: 0x00014569
	private void OnDisable()
	{
		if (this.isInteracting)
		{
			ExtEvent onInterractStop = this._OnInterractStop;
			if (onInterractStop != null)
			{
				onInterractStop.Invoke();
			}
			this.isInteracting = false;
		}
	}

	// Token: 0x040003E7 RID: 999
	[SerializeField]
	private FloatRef _fillTime;

	// Token: 0x040003E8 RID: 1000
	[SerializeField]
	private FloatRef _emptyTime;

	// Token: 0x040003E9 RID: 1001
	[SerializeField]
	private FloatRef _currentInteractionProgress;

	// Token: 0x040003EA RID: 1002
	[SerializeField]
	private ExtEvent _OnFocusGained;

	// Token: 0x040003EB RID: 1003
	[SerializeField]
	private ExtEvent _OnFocusLost;

	// Token: 0x040003EC RID: 1004
	[SerializeField]
	private ExtEvent<GameObject> _OnInterract;

	// Token: 0x040003ED RID: 1005
	[SerializeField]
	private ExtEvent<GameObject> _OnInterractStart;

	// Token: 0x040003EE RID: 1006
	[SerializeField]
	private ExtEvent _OnInterractStop;

	// Token: 0x040003F0 RID: 1008
	private GameObject _interactor;

	// Token: 0x040003F1 RID: 1009
	private float _interactionTime;

	// Token: 0x040003F2 RID: 1010
	private float _timeMultiplier = 1f;
}
