using System;
using System.Linq;
using UnityEngine;

// Token: 0x020000BF RID: 191
public class OverlayManager_Woman_Hair : MonoBehaviour
{
	// Token: 0x060005A3 RID: 1443 RVA: 0x00019B68 File Offset: 0x00017D68
	private void SetReferences()
	{
		SpriteRenderer[] componentsInChildren = base.GetComponentsInChildren<SpriteRenderer>();
		this._base = componentsInChildren.FirstOrDefault<SpriteRenderer>((SpriteRenderer x) => x.name.Contains("Base"));
		this._gradient = componentsInChildren.FirstOrDefault<SpriteRenderer>((SpriteRenderer x) => x.name.Contains("Gradient"));
	}

	// Token: 0x060005A4 RID: 1444 RVA: 0x00019BD2 File Offset: 0x00017DD2
	public void SetBaseColor(Color color)
	{
		this._base.color = color;
	}

	// Token: 0x060005A5 RID: 1445 RVA: 0x00019BE0 File Offset: 0x00017DE0
	public void SetGradientColor(Color color)
	{
		this._gradient.color = color;
	}

	// Token: 0x040004B3 RID: 1203
	[SerializeField]
	private SpriteRenderer _base;

	// Token: 0x040004B4 RID: 1204
	[SerializeField]
	private SpriteRenderer _gradient;
}
