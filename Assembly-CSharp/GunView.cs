using System;
using UnityEngine;

// Token: 0x02000085 RID: 133
public class GunView : MonoBehaviour
{
	// Token: 0x170000A7 RID: 167
	// (get) Token: 0x06000424 RID: 1060 RVA: 0x00013E2B File Offset: 0x0001202B
	// (set) Token: 0x06000425 RID: 1061 RVA: 0x00013E33 File Offset: 0x00012033
	public GameObject goHandLeft { get; private set; }

	// Token: 0x170000A8 RID: 168
	// (get) Token: 0x06000426 RID: 1062 RVA: 0x00013E3C File Offset: 0x0001203C
	// (set) Token: 0x06000427 RID: 1063 RVA: 0x00013E44 File Offset: 0x00012044
	public GameObject goHandRight { get; private set; }

	// Token: 0x170000A9 RID: 169
	// (get) Token: 0x06000428 RID: 1064 RVA: 0x00013E4D File Offset: 0x0001204D
	// (set) Token: 0x06000429 RID: 1065 RVA: 0x00013E55 File Offset: 0x00012055
	public LineRenderer gamepadAimLineTop { get; private set; }

	// Token: 0x170000AA RID: 170
	// (get) Token: 0x0600042A RID: 1066 RVA: 0x00013E5E File Offset: 0x0001205E
	// (set) Token: 0x0600042B RID: 1067 RVA: 0x00013E66 File Offset: 0x00012066
	public LineRenderer gamepadAimLineBottom { get; private set; }
}
