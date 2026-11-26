using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020000A2 RID: 162
public class InverseMaskImage : Image
{
	// Token: 0x170000BD RID: 189
	// (get) Token: 0x060004C5 RID: 1221 RVA: 0x0001677D File Offset: 0x0001497D
	public override Material materialForRendering
	{
		get
		{
			Material material = new Material(base.materialForRendering);
			material.SetInt("_StencilComp", 6);
			return material;
		}
	}
}
