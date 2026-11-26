using System;
using UnityEngine;

// Token: 0x0200004E RID: 78
public class CycleActiveChild : MonoBehaviour
{
	// Token: 0x06000270 RID: 624 RVA: 0x0000DAFC File Offset: 0x0000BCFC
	public void CycleNext()
	{
		Transform transform = base.transform;
		int childCount = transform.childCount;
		if (childCount == 0)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < childCount; i++)
		{
			if (transform.GetChild(i).gameObject.activeSelf)
			{
				num = i;
				break;
			}
		}
		int num2 = (num + 1) % childCount;
		for (int j = 0; j < childCount; j++)
		{
			transform.GetChild(j).gameObject.SetActive(j == num2);
		}
	}
}
