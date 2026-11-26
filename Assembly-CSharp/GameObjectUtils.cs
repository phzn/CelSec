using System;
using System.Collections.Generic;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200007D RID: 125
public class GameObjectUtils : MonoBehaviour
{
	// Token: 0x060003BF RID: 959 RVA: 0x00012A58 File Offset: 0x00010C58
	public static List<GameObject> SpawnMultipleInRandomRangeAroundPoint(GameObject prefab, Transform point, Vector2 range, int amount)
	{
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < amount; i++)
		{
			Vector3 vector = new Vector3(Random.Range(-range.x, range.x), Random.Range(-range.y, range.y), 0f);
			GameObject gameObject = Object.Instantiate<GameObject>(prefab, point.position + vector, Quaternion.identity);
			list.Add(gameObject);
		}
		return list;
	}

	// Token: 0x060003C0 RID: 960 RVA: 0x00012AC7 File Offset: 0x00010CC7
	public static void SetActive(GameObject gameObject, BoolSO boolSO)
	{
		gameObject.SetActive(boolSO.value);
	}

	// Token: 0x060003C1 RID: 961 RVA: 0x00012AD5 File Offset: 0x00010CD5
	public static void SetActive(GameObject gameObject, BoolSO boolSO, bool invert)
	{
		if (invert)
		{
			gameObject.SetActive(!boolSO.value);
			return;
		}
		gameObject.SetActive(boolSO.value);
	}
}
