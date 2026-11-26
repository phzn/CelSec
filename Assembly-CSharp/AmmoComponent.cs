using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000003 RID: 3
public class AmmoComponent : MonoBehaviour
{
	// Token: 0x06000003 RID: 3 RVA: 0x000020C0 File Offset: 0x000002C0
	private void LateUpdate()
	{
		foreach (AmmoCurrentAndMax ammoCurrentAndMax in this.currentAndMaxAmmos)
		{
			if (ammoCurrentAndMax.current.value > ammoCurrentAndMax.max.value)
			{
				ammoCurrentAndMax.current.value = ammoCurrentAndMax.max.value;
			}
		}
	}

	// Token: 0x04000004 RID: 4
	[SerializeField]
	private List<AmmoCurrentAndMax> currentAndMaxAmmos;
}
