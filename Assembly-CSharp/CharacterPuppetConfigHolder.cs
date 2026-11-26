using System;
using UnityEngine;

// Token: 0x0200002C RID: 44
public class CharacterPuppetConfigHolder : MonoBehaviour
{
	// Token: 0x1700001A RID: 26
	// (get) Token: 0x06000100 RID: 256 RVA: 0x00006A6C File Offset: 0x00004C6C
	// (set) Token: 0x06000101 RID: 257 RVA: 0x00006A74 File Offset: 0x00004C74
	public CharacterPuppetConfig defaultConfig { get; private set; }

	// Token: 0x1700001B RID: 27
	// (get) Token: 0x06000102 RID: 258 RVA: 0x00006A7D File Offset: 0x00004C7D
	// (set) Token: 0x06000103 RID: 259 RVA: 0x00006A85 File Offset: 0x00004C85
	public CharacterPuppetConfig runtimeConfig { get; private set; }

	// Token: 0x06000104 RID: 260 RVA: 0x00006A8E File Offset: 0x00004C8E
	private void Awake()
	{
		this.runtimeConfig = Object.Instantiate<CharacterPuppetConfig>(this.defaultConfig);
	}

	// Token: 0x06000105 RID: 261 RVA: 0x00006AA1 File Offset: 0x00004CA1
	private void TryInvokeOnDefaultConfigChange()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (this.defaultConfig != null)
		{
			this.runtimeConfig.CopyFrom(this.defaultConfig);
		}
	}
}
