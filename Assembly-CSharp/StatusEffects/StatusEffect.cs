using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using UnityEngine;
using WorkflowSO;

namespace StatusEffects
{
	// Token: 0x02000187 RID: 391
	[CreateAssetMenu(fileName = "StatusEffect_")]
	public class StatusEffect : SerializedScriptableObject
	{
		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000A28 RID: 2600 RVA: 0x0002A9A7 File Offset: 0x00028BA7
		// (set) Token: 0x06000A29 RID: 2601 RVA: 0x0002A9AF File Offset: 0x00028BAF
		public string effectName { get; private set; } = "EffectName";

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000A2A RID: 2602 RVA: 0x0002A9B8 File Offset: 0x00028BB8
		// (set) Token: 0x06000A2B RID: 2603 RVA: 0x0002A9C0 File Offset: 0x00028BC0
		public string description { get; private set; } = "Lorem ipsum dolor sit amet, consectetur adipisicing elit";

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000A2C RID: 2604 RVA: 0x0002A9C9 File Offset: 0x00028BC9
		// (set) Token: 0x06000A2D RID: 2605 RVA: 0x0002A9D1 File Offset: 0x00028BD1
		public bool isStackable { get; private set; }

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000A2E RID: 2606 RVA: 0x0002A9DA File Offset: 0x00028BDA
		// (set) Token: 0x06000A2F RID: 2607 RVA: 0x0002A9E2 File Offset: 0x00028BE2
		public bool isHidden { get; private set; }

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000A30 RID: 2608 RVA: 0x0002A9EB File Offset: 0x00028BEB
		// (set) Token: 0x06000A31 RID: 2609 RVA: 0x0002A9F3 File Offset: 0x00028BF3
		public Sprite icon { get; private set; }

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000A32 RID: 2610 RVA: 0x0002A9FC File Offset: 0x00028BFC
		// (set) Token: 0x06000A33 RID: 2611 RVA: 0x0002AA04 File Offset: 0x00028C04
		public List<BoolRef> removeBlockers { get; private set; } = new List<BoolRef>();

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000A34 RID: 2612 RVA: 0x0002AA0D File Offset: 0x00028C0D
		public bool canBeRemoved
		{
			get
			{
				return !this.removeBlockers.Any<BoolRef>((BoolRef x) => x.value);
			}
		}

		// Token: 0x06000A35 RID: 2613 RVA: 0x0002AA3C File Offset: 0x00028C3C
		public void OnUpdate(StatusEffect.Context context)
		{
			this._actions.ForEach(delegate(IStatusEffectAction x)
			{
				x.OnUpdate(context);
			});
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x0002AA70 File Offset: 0x00028C70
		public void OnAdd(StatusEffect.Context context)
		{
			this._actions.ForEach(delegate(IStatusEffectAction x)
			{
				x.OnAdd(context);
			});
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x0002AAA4 File Offset: 0x00028CA4
		public void OnRemove(StatusEffect.Context context)
		{
			this._actions.ForEach(delegate(IStatusEffectAction x)
			{
				x.OnRemove(context);
			});
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x0002AAD5 File Offset: 0x00028CD5
		public override string ToString()
		{
			return base.name;
		}

		// Token: 0x040008F5 RID: 2293
		[OdinSerialize]
		private List<IStatusEffectAction> _actions = new List<IStatusEffectAction>();

		// Token: 0x0200028D RID: 653
		public interface IContext
		{
			// Token: 0x17000236 RID: 566
			// (get) Token: 0x06000E49 RID: 3657
			Entity target { get; }

			// Token: 0x17000237 RID: 567
			// (get) Token: 0x06000E4A RID: 3658
			float? maxDuration { get; }

			// Token: 0x17000238 RID: 568
			// (get) Token: 0x06000E4B RID: 3659
			float? remainingDuration { get; }
		}

		// Token: 0x0200028E RID: 654
		public readonly struct Context : StatusEffect.IContext
		{
			// Token: 0x17000239 RID: 569
			// (get) Token: 0x06000E4C RID: 3660 RVA: 0x00034A95 File Offset: 0x00032C95
			public Entity target { get; }

			// Token: 0x1700023A RID: 570
			// (get) Token: 0x06000E4D RID: 3661 RVA: 0x00034A9D File Offset: 0x00032C9D
			public float? remainingDuration { get; }

			// Token: 0x1700023B RID: 571
			// (get) Token: 0x06000E4E RID: 3662 RVA: 0x00034AA5 File Offset: 0x00032CA5
			public float? maxDuration { get; }

			// Token: 0x06000E4F RID: 3663 RVA: 0x00034AB0 File Offset: 0x00032CB0
			public Context(Entity target, float? remainingDuration = null, float? maxDuration = null)
			{
				this.target = target;
				this.maxDuration = maxDuration;
				float? num = remainingDuration;
				this.remainingDuration = ((num != null) ? num : maxDuration);
			}
		}
	}
}
