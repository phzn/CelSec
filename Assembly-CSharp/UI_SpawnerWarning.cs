using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200014C RID: 332
public class UI_SpawnerWarning : MonoBehaviour
{
	// Token: 0x060008DD RID: 2269 RVA: 0x00024DBC File Offset: 0x00022FBC
	public void AddDamageIndicator(GameObject indicatorSource)
	{
		GameObject gameObject = Object.Instantiate<GameObject>(this._damageIndicatorPrefab, this._canvas.transform);
		this._indicatorsBySpawningSpawner.Add(new ValueTuple<GameObject, GameObject>(indicatorSource, gameObject));
		this.UpdateIndicators();
	}

	// Token: 0x060008DE RID: 2270 RVA: 0x00024DF8 File Offset: 0x00022FF8
	public void AddBreakIndicator(GameObject indicatorSource)
	{
		GameObject gameObject = Object.Instantiate<GameObject>(this._breakIndicatorPrefab, this._canvas.transform);
		this._indicatorsBySpawningSpawner.Add(new ValueTuple<GameObject, GameObject>(indicatorSource, gameObject));
		this.UpdateIndicators();
	}

	// Token: 0x060008DF RID: 2271 RVA: 0x00024E34 File Offset: 0x00023034
	private void Update()
	{
		this._indicatorsBySpawningSpawner.RemoveAll((ValueTuple<GameObject, GameObject> pair) => pair.Item1 == null);
		this._indicatorsBySpawningSpawner.RemoveAll((ValueTuple<GameObject, GameObject> pair) => pair.Item2 == null);
		this.UpdateIndicators();
	}

	// Token: 0x060008E0 RID: 2272 RVA: 0x00024EA0 File Offset: 0x000230A0
	private void UpdateIndicators()
	{
		foreach (ValueTuple<GameObject, GameObject> valueTuple in this._indicatorsBySpawningSpawner)
		{
			GameObject item = valueTuple.Item1;
			GameObject item2 = valueTuple.Item2;
			RectTransform component = this._canvas.GetComponent<RectTransform>();
			Vector2 vector = Camera.main.WorldToViewportPoint(item.transform.position + Vector3.up * this._targetYOffset);
			Vector2 vector2 = new Vector2(vector.x * component.sizeDelta.x - component.sizeDelta.x * 0.5f, vector.y * component.sizeDelta.y - component.sizeDelta.y * 0.5f);
			if (vector.x <= 0f || vector.x >= 1f || vector.y <= 0f || vector.y >= 1f)
			{
				Vector2 vector3 = new Vector2(0f, 0f);
				Vector2 normalized = (vector2 - vector3).normalized;
				Vector2 vector4 = vector3 + new Vector2(0f, this._sourceYOffset) + normalized * this._distanceFromEdge * 2f;
				vector4.x = Mathf.Clamp(vector4.x, -component.sizeDelta.x / 2f + this._distanceFromEdge, component.sizeDelta.x / 2f - this._distanceFromEdge);
				vector4.y = Mathf.Clamp(vector4.y, -component.sizeDelta.y / 2f + this._distanceFromEdge, component.sizeDelta.y / 2f - this._distanceFromEdge);
				Vector3 vector5 = Vector3.ProjectOnPlane(item.transform.position + Vector3.up * this._targetYOffset - Camera.main.transform.position, Camera.main.transform.forward);
				float num = Vector3.SignedAngle(Camera.main.transform.right, vector5, Camera.main.transform.forward);
				item2.transform.localRotation = Quaternion.Euler(0f, 0f, num);
				item2.GetComponent<RectTransform>().localPosition = vector4 + item2.transform.right * this._arrowDistanceFromPivot;
				item2.SetActive(true);
			}
			else
			{
				item2.SetActive(false);
			}
		}
	}

	// Token: 0x04000769 RID: 1897
	[SerializeField]
	private GameObject _damageIndicatorPrefab;

	// Token: 0x0400076A RID: 1898
	[SerializeField]
	private GameObject _breakIndicatorPrefab;

	// Token: 0x0400076B RID: 1899
	[SerializeField]
	private Canvas _canvas;

	// Token: 0x0400076C RID: 1900
	private List<ValueTuple<GameObject, GameObject>> _indicatorsBySpawningSpawner = new List<ValueTuple<GameObject, GameObject>>();

	// Token: 0x0400076D RID: 1901
	[SerializeField]
	private float _arrowDistanceFromPivot = 20f;

	// Token: 0x0400076E RID: 1902
	[SerializeField]
	private float _sourceYOffset = -300f;

	// Token: 0x0400076F RID: 1903
	[SerializeField]
	private float _targetYOffset = 1.5f;

	// Token: 0x04000770 RID: 1904
	[SerializeField]
	private float _distanceFromEdge = 100f;
}
