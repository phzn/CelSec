using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000056 RID: 86
public static class DifficultyText
{
	// Token: 0x060002A0 RID: 672 RVA: 0x0000E268 File Offset: 0x0000C468
	public static string Get(string context, string english)
	{
		SheetSO sheetSO = LocalizationRuntime.Sheet;
		if (sheetSO == null)
		{
			sheetSO = Resources.Load<SheetSO>("Sheet_Translations");
		}
		StringSO stringSO = Resources.Load<StringSO>("Settings/String_Setting_Language");
		string text;
		if (!(sheetSO != null) || !(stringSO != null) || !sheetSO.TryGet<string>(context, stringSO.value, out text) || string.IsNullOrWhiteSpace(text))
		{
			return english;
		}
		return text;
	}

	// Token: 0x04000259 RID: 601
	public const string NormalContext = "Label for the Normal difficulty option";

	// Token: 0x0400025A RID: 602
	public const string HardContext = "Label for the Hard difficulty option";
}
