using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000126 RID: 294
[Serializable]
public class IndicatorConfig
{
	// Token: 0x1700013F RID: 319
	// (get) Token: 0x060007E4 RID: 2020 RVA: 0x00021C64 File Offset: 0x0001FE64
	// (set) Token: 0x060007E5 RID: 2021 RVA: 0x00021C6C File Offset: 0x0001FE6C
	public BoolGO shouldShow { get; private set; }

	// Token: 0x17000140 RID: 320
	// (get) Token: 0x060007E6 RID: 2022 RVA: 0x00021C75 File Offset: 0x0001FE75
	// (set) Token: 0x060007E7 RID: 2023 RVA: 0x00021C7D File Offset: 0x0001FE7D
	public Sprite icon { get; private set; }
}
