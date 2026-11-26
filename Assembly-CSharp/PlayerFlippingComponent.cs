using System;
using System.Collections.Generic;
using System.Linq;
using MEC;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000CD RID: 205
public class PlayerFlippingComponent : MonoBehaviour, ILoggable
{
	// Token: 0x170000F4 RID: 244
	// (get) Token: 0x060005F2 RID: 1522 RVA: 0x0001A71E File Offset: 0x0001891E
	// (set) Token: 0x060005F3 RID: 1523 RVA: 0x0001A726 File Offset: 0x00018926
	public bool debugMessages { get; private set; }

	// Token: 0x060005F4 RID: 1524 RVA: 0x0001A72F File Offset: 0x0001892F
	private void OnEnable()
	{
		Timing.DoDelayDo(0.1f, delegate
		{
			this.ignoreEverything = true;
		}, delegate
		{
			this.ignoreEverything = false;
		}, base.gameObject, "PlayerFlippingComponentOnEnable", SingletonBehavior.Overwrite);
	}

	// Token: 0x060005F5 RID: 1525 RVA: 0x0001A760 File Offset: 0x00018960
	private void Update()
	{
		Transform transform = this._characterPuppetGO.transform;
		Vector3 eulerAngles = this._characterPuppetGO.transform.localRotation.eulerAngles;
		float? num = new float?((float)(this._isFacingForward.value ? 0 : 180));
		transform.localRotation = Quaternion.Euler(eulerAngles.Copy(null, num, null));
		if (this.ignoreEverything)
		{
			return;
		}
		if (this._stoppers.Any<BoolSO>((BoolSO x) => x.value))
		{
			return;
		}
		bool flag = this._isFacingForward.value;
		if (this._mouseAimStoppers.Any<BoolRef>((BoolRef x) => x.value))
		{
			Vector3 lastFramePosition = this._lastFramePosition;
			num = new float?(0f);
			Vector3 vector = lastFramePosition.Copy(null, num, null);
			Vector3 position = base.transform.position;
			num = new float?(0f);
			Vector2 vector2 = vector.To(position.Copy(null, num, null));
			if (Mathf.Sign(vector2.x) != Mathf.Sign(this._currentHorizontalTravel))
			{
				this.Log(string.Format("Resetting horizontal travel due to direction change. Previous: {0}, New: {1}", this._currentHorizontalTravel, vector2.x), "Update");
				this._currentHorizontalTravel = 0f;
			}
			this._currentHorizontalTravel += vector2.x;
			this.Log(string.Format("Current Horizontal Travel: {0}", this._currentHorizontalTravel), "Update");
			if (Mathf.Abs(this._currentHorizontalTravel) > this._distanceToFlip)
			{
				this.Log(string.Format("Flipping character. Current Horizontal Travel: {0}, Distance to Flip: {1}", this._currentHorizontalTravel, this._distanceToFlip), "Update");
				flag = vector2.x > 0f;
				this._currentHorizontalTravel = 0f;
			}
		}
		else
		{
			flag = this._input.aimPosition.x >= base.transform.position.x;
		}
		this._isFacingForward.value = flag;
		this._lastFramePosition = base.transform.position;
	}

	// Token: 0x040004F0 RID: 1264
	[SerializeField]
	private InputSO _input;

	// Token: 0x040004F1 RID: 1265
	[SerializeField]
	private GameObject _characterPuppetGO;

	// Token: 0x040004F2 RID: 1266
	[SerializeField]
	private BoolGO _isFacingForward;

	// Token: 0x040004F3 RID: 1267
	[SerializeField]
	private List<BoolSO> _stoppers;

	// Token: 0x040004F4 RID: 1268
	[SerializeField]
	private List<BoolRef> _mouseAimStoppers;

	// Token: 0x040004F5 RID: 1269
	[SerializeField]
	private float _distanceToFlip = 0.1f;

	// Token: 0x040004F6 RID: 1270
	private Vector3 _lastFramePosition;

	// Token: 0x040004F7 RID: 1271
	private float _currentHorizontalTravel;

	// Token: 0x040004F9 RID: 1273
	private bool ignoreEverything = true;
}
