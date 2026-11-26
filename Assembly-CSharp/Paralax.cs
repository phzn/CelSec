using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000C0 RID: 192
[DefaultExecutionOrder(1000)]
public class Paralax : MonoBehaviour
{
	// Token: 0x060005A7 RID: 1447 RVA: 0x00019BF6 File Offset: 0x00017DF6
	private void Awake()
	{
		this._startPosition = base.transform.position.AsVector2();
	}

	// Token: 0x060005A8 RID: 1448 RVA: 0x00019C0E File Offset: 0x00017E0E
	private void OnEnable()
	{
		this._currentCameraPosition.OnChange_Register(new Action<Vector2>(this.UpdateParalaxedPosition), true);
	}

	// Token: 0x060005A9 RID: 1449 RVA: 0x00019C28 File Offset: 0x00017E28
	private void OnDisable()
	{
		this._currentCameraPosition.OnChange_Unregister(new Action<Vector2>(this.UpdateParalaxedPosition));
	}

	// Token: 0x060005AA RID: 1450 RVA: 0x00019C41 File Offset: 0x00017E41
	private void UpdateParalaxedPosition(Vector2 newPosition)
	{
		base.transform.position = Vector2.Lerp(this._startPosition, this._currentCameraPosition.value, this._amount).AsVector3();
	}

	// Token: 0x040004B5 RID: 1205
	[SerializeField]
	[Range(0f, 1f)]
	private float _amount = 0.05f;

	// Token: 0x040004B6 RID: 1206
	[SerializeField]
	private Vector2SO _currentCameraPosition;

	// Token: 0x040004B7 RID: 1207
	private Vector2 _startPosition;
}
