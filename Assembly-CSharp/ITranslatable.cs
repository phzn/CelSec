using System;

// Token: 0x020000A5 RID: 165
public interface ITranslatable
{
	// Token: 0x170000C3 RID: 195
	// (get) Token: 0x060004D8 RID: 1240
	string originalText { get; }

	// Token: 0x170000C4 RID: 196
	// (get) Token: 0x060004D9 RID: 1241
	string translatedText { get; }

	// Token: 0x170000C5 RID: 197
	// (get) Token: 0x060004DA RID: 1242
	string context { get; }
}
