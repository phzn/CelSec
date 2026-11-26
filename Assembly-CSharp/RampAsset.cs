using System;
using UnityEngine;

// Token: 0x02000180 RID: 384
[CreateAssetMenu]
public class RampAsset : ScriptableObject
{
	// Token: 0x04000890 RID: 2192
	public Gradient gradient = new Gradient();

	// Token: 0x04000891 RID: 2193
	public int size = 16;

	// Token: 0x04000892 RID: 2194
	public bool up;

	// Token: 0x04000893 RID: 2195
	public bool overwriteExisting = true;
}
