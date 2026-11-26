using System;
using System.Collections.Generic;
using System.Linq;
using Cinemachine;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000025 RID: 37
[DefaultExecutionOrder(60)]
public class CameraTargetController : MonoBehaviour, ILoggable
{
	// Token: 0x17000012 RID: 18
	// (get) Token: 0x060000D5 RID: 213 RVA: 0x00005D52 File Offset: 0x00003F52
	// (set) Token: 0x060000D6 RID: 214 RVA: 0x00005D5A File Offset: 0x00003F5A
	public bool debugMessages { get; private set; }

	// Token: 0x060000D7 RID: 215 RVA: 0x00005D64 File Offset: 0x00003F64
	private void LateUpdate()
	{
		if (this._blockers.Any<BoolRef>((BoolRef x) => x.value))
		{
			return;
		}
		float num = this._aimWeight;
		if (this._aimWeightIsBlocked)
		{
			num = 0f;
		}
		Vector2 vector = new Vector2((float)Screen.width / 2f, (float)Screen.height / 2f);
		Vector2 vector2 = Camera.main.WorldToScreenPoint(this._input.aimPosition) - vector;
		vector2.x /= (float)Screen.width / 2f;
		vector2.y /= (float)Screen.height / 2f;
		vector2 *= num;
		this._cameraTarget.transform.position = this._desiredCameraPosition.value + vector2;
		Transform transform = this._cameraTarget.transform;
		Vector3 position = this._cameraTarget.transform.position;
		float? num2 = new float?((float)(-10));
		transform.position = position.Copy(null, null, num2);
		CinemachineVirtualCameraBase camera = this._camera;
		Vector3 position2 = this._camera.transform.position;
		num2 = new float?((float)(-10));
		camera.ForceCameraPosition(position2.Copy(null, null, num2), this._camera.transform.rotation);
		if (this._teleportRequested)
		{
			this._teleportRequested = false;
			this._camera.UpdateCameraState(Vector3.up, 1000f);
			this._camera.ForceCameraPosition(this._camera.State.FinalPosition, Quaternion.identity);
			this._camera.PreviousStateIsValid = false;
		}
	}

	// Token: 0x060000D8 RID: 216 RVA: 0x00005F3B File Offset: 0x0000413B
	public void BlockAimWeight(bool block)
	{
		this._aimWeightIsBlocked = block;
	}

	// Token: 0x060000D9 RID: 217 RVA: 0x00005F44 File Offset: 0x00004144
	public void RequestTeleport()
	{
		this._teleportRequested = true;
	}

	// Token: 0x04000109 RID: 265
	[SerializeField]
	[Range(0f, 3f)]
	private float _aimWeight = 1f;

	// Token: 0x0400010A RID: 266
	[SerializeField]
	private Transform _cameraTarget;

	// Token: 0x0400010B RID: 267
	[SerializeField]
	private Vector2SO _desiredCameraPosition;

	// Token: 0x0400010C RID: 268
	[SerializeField]
	private InputSO _input;

	// Token: 0x0400010D RID: 269
	[SerializeField]
	private CinemachineVirtualCamera _camera;

	// Token: 0x0400010E RID: 270
	[SerializeField]
	private List<BoolRef> _blockers;

	// Token: 0x04000110 RID: 272
	private bool _aimWeightIsBlocked;

	// Token: 0x04000111 RID: 273
	private bool _teleportRequested;
}
