using System;
using UnityEngine;

// Token: 0x020000FD RID: 253
[RequireComponent(typeof(CompositeCollider2D))]
public class ShadowCaster2DCreator : MonoBehaviour
{
	// Token: 0x040005FF RID: 1535
	[SerializeField]
	private bool selfShadows = true;

	// Token: 0x04000600 RID: 1536
	[SerializeField]
	private ShadowCaster2DCreator.HoleHandlingMode holeHandling = ShadowCaster2DCreator.HoleHandlingMode.StitchPaths;

	// Token: 0x02000234 RID: 564
	public enum HoleHandlingMode
	{
		// Token: 0x04000B09 RID: 2825
		SeparateCasters,
		// Token: 0x04000B0A RID: 2826
		StitchPaths
	}
}
