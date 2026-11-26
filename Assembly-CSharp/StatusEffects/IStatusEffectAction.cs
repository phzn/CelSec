using System;

namespace StatusEffects
{
	// Token: 0x02000188 RID: 392
	public interface IStatusEffectAction
	{
		// Token: 0x06000A3A RID: 2618
		void OnUpdate(StatusEffect.Context context);

		// Token: 0x06000A3B RID: 2619
		void OnAdd(StatusEffect.Context context);

		// Token: 0x06000A3C RID: 2620
		void OnRemove(StatusEffect.Context context);
	}
}
