using System;

// Token: 0x020000A4 RID: 164
public interface ITransitionAnimation
{
	// Token: 0x060004D2 RID: 1234
	void PlayTransition_In(float duration);

	// Token: 0x060004D3 RID: 1235
	void PlayTransition_Out(float duration);

	// Token: 0x14000024 RID: 36
	// (add) Token: 0x060004D4 RID: 1236
	// (remove) Token: 0x060004D5 RID: 1237
	event Action OnCompleteIn;

	// Token: 0x14000025 RID: 37
	// (add) Token: 0x060004D6 RID: 1238
	// (remove) Token: 0x060004D7 RID: 1239
	event Action OnCompleteOut;
}
