using System;
using UnityEngine;

namespace Spine.Unity.Examples
{
	// Token: 0x02000199 RID: 409
	public class SlotTintBlackFollower : MonoBehaviour
	{
		// Token: 0x06000A93 RID: 2707 RVA: 0x0002C087 File Offset: 0x0002A287
		private void Start()
		{
			this.Initialize(false);
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x0002C090 File Offset: 0x0002A290
		public void Initialize(bool overwrite)
		{
			if (overwrite || this.mb == null)
			{
				this.mb = new MaterialPropertyBlock();
				this.mr = base.GetComponent<MeshRenderer>();
				this.slot = base.GetComponent<ISkeletonComponent>().Skeleton.FindSlot(this.slotName);
				this.colorPropertyId = Shader.PropertyToID(this.colorPropertyName);
				this.blackPropertyId = Shader.PropertyToID(this.blackPropertyName);
			}
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x0002C100 File Offset: 0x0002A300
		public void Update()
		{
			Slot slot = this.slot;
			if (slot == null)
			{
				return;
			}
			this.mb.SetColor(this.colorPropertyId, slot.GetColor());
			this.mb.SetColor(this.blackPropertyId, slot.GetColorTintBlack());
			this.mr.SetPropertyBlock(this.mb);
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x0002C157 File Offset: 0x0002A357
		private void OnDisable()
		{
			this.mb.Clear();
			this.mr.SetPropertyBlock(this.mb);
		}

		// Token: 0x0400094B RID: 2379
		[SpineSlot("", "", false, true, false)]
		[SerializeField]
		protected string slotName;

		// Token: 0x0400094C RID: 2380
		[SerializeField]
		protected string colorPropertyName = "_Color";

		// Token: 0x0400094D RID: 2381
		[SerializeField]
		protected string blackPropertyName = "_Black";

		// Token: 0x0400094E RID: 2382
		public Slot slot;

		// Token: 0x0400094F RID: 2383
		private MeshRenderer mr;

		// Token: 0x04000950 RID: 2384
		private MaterialPropertyBlock mb;

		// Token: 0x04000951 RID: 2385
		private int colorPropertyId;

		// Token: 0x04000952 RID: 2386
		private int blackPropertyId;
	}
}
