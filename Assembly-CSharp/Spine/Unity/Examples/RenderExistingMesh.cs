using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity.Examples
{
	// Token: 0x02000195 RID: 405
	[ExecuteAlways]
	[RequireComponent(typeof(MeshRenderer))]
	[RequireComponent(typeof(MeshFilter))]
	public class RenderExistingMesh : MonoBehaviour
	{
		// Token: 0x06000A7E RID: 2686 RVA: 0x0002BBD0 File Offset: 0x00029DD0
		private void Awake()
		{
			if (this.referenceRenderer == null)
			{
				this.referenceRenderer = base.transform.parent.GetComponentInParent<MeshRenderer>();
			}
			SkeletonAnimation component = this.referenceRenderer.GetComponent<SkeletonAnimation>();
			if (component)
			{
				component.OnMeshAndMaterialsUpdated -= this.UpdateOnCallback;
				component.OnMeshAndMaterialsUpdated += this.UpdateOnCallback;
				this.updateViaSkeletonCallback = true;
			}
			this.referenceMeshFilter = this.referenceRenderer.GetComponent<MeshFilter>();
			this.ownRenderer = base.GetComponent<MeshRenderer>();
			this.ownMeshFilter = base.GetComponent<MeshFilter>();
			this.InitializeDict();
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x0002BC6F File Offset: 0x00029E6F
		private void LateUpdate()
		{
			if (this.updateViaSkeletonCallback)
			{
				return;
			}
			this.UpdateMaterials();
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x0002BC80 File Offset: 0x00029E80
		private void UpdateOnCallback(SkeletonRenderer r)
		{
			this.UpdateMaterials();
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x0002BC88 File Offset: 0x00029E88
		private void UpdateMaterials()
		{
			this.ownMeshFilter.sharedMesh = this.referenceMeshFilter.sharedMesh;
			Material[] array = this.referenceRenderer.sharedMaterials;
			if (this.sharedMaterials.Length != array.Length)
			{
				this.sharedMaterials = new Material[array.Length];
			}
			for (int i = 0; i < array.Length; i++)
			{
				Material material = array[i];
				if (this.replacementMaterialDict.ContainsKey(material))
				{
					this.sharedMaterials[i] = this.replacementMaterialDict[material];
				}
			}
			this.ownRenderer.sharedMaterials = this.sharedMaterials;
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x0002BD18 File Offset: 0x00029F18
		private void InitializeDict()
		{
			this.replacementMaterialDict.Clear();
			for (int i = 0; i < this.replacementMaterials.Length; i++)
			{
				RenderExistingMesh.MaterialReplacement materialReplacement = this.replacementMaterials[i];
				this.replacementMaterialDict[materialReplacement.originalMaterial] = materialReplacement.replacementMaterial;
			}
		}

		// Token: 0x04000930 RID: 2352
		public MeshRenderer referenceRenderer;

		// Token: 0x04000931 RID: 2353
		private bool updateViaSkeletonCallback;

		// Token: 0x04000932 RID: 2354
		private MeshFilter referenceMeshFilter;

		// Token: 0x04000933 RID: 2355
		private MeshRenderer ownRenderer;

		// Token: 0x04000934 RID: 2356
		private MeshFilter ownMeshFilter;

		// Token: 0x04000935 RID: 2357
		public RenderExistingMesh.MaterialReplacement[] replacementMaterials = new RenderExistingMesh.MaterialReplacement[0];

		// Token: 0x04000936 RID: 2358
		private Dictionary<Material, Material> replacementMaterialDict = new Dictionary<Material, Material>();

		// Token: 0x04000937 RID: 2359
		private Material[] sharedMaterials = new Material[0];

		// Token: 0x02000298 RID: 664
		[Serializable]
		public struct MaterialReplacement
		{
			// Token: 0x04000C11 RID: 3089
			public Material originalMaterial;

			// Token: 0x04000C12 RID: 3090
			public Material replacementMaterial;
		}
	}
}
