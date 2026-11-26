using System;
using UnityEngine;

// Token: 0x02000006 RID: 6
public class Waterfall : MonoBehaviour
{
	// Token: 0x0600000D RID: 13 RVA: 0x000021E0 File Offset: 0x000003E0
	private void Update()
	{
		base.GetComponent<Renderer>().material.mainTextureOffset = new Vector2(0f, Time.time * this.speed);
	}

	// Token: 0x0400000C RID: 12
	public float speed;
}
