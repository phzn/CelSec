using System;
using UnityEngine;

// Token: 0x02000184 RID: 388
public class Readme : ScriptableObject
{
	// Token: 0x040008B1 RID: 2225
	public Texture2D icon;

	// Token: 0x040008B2 RID: 2226
	public string title;

	// Token: 0x040008B3 RID: 2227
	public Readme.Section[] sections;

	// Token: 0x040008B4 RID: 2228
	public bool loadedLayout;

	// Token: 0x02000287 RID: 647
	[Serializable]
	public class Section
	{
		// Token: 0x04000BF1 RID: 3057
		public string heading;

		// Token: 0x04000BF2 RID: 3058
		public string text;

		// Token: 0x04000BF3 RID: 3059
		public string linkText;

		// Token: 0x04000BF4 RID: 3060
		public string url;
	}
}
