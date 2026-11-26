using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Spine.Unity;
using UnityEngine;

// Token: 0x02000179 RID: 377
[RequireComponent(typeof(SkeletonRenderer))]
public class SpineAtlasOverrider2 : MonoBehaviour
{
	// Token: 0x060009DA RID: 2522 RVA: 0x00028914 File Offset: 0x00026B14
	private void Reset()
	{
		this.textureFolder = base.gameObject.name;
		string text = Application.streamingAssetsPath;
		if (!string.IsNullOrEmpty(this.textureFolder))
		{
			text = Path.Combine(Application.streamingAssetsPath, this.textureFolder);
		}
		if (!Directory.Exists(text))
		{
			try
			{
				Directory.CreateDirectory(text);
				Debug.Log("[SpineOverrider] Folder did not exist. Created: " + text);
			}
			catch (Exception ex)
			{
				Debug.LogError("[SpineOverrider] Could not create directory at " + text + ". Error: " + ex.Message);
			}
		}
	}

	// Token: 0x060009DB RID: 2523 RVA: 0x000289A8 File Offset: 0x00026BA8
	public IEnumerator Start()
	{
		SkeletonRenderer component = base.GetComponent<SkeletonRenderer>();
		if (component == null)
		{
			yield break;
		}
		if (component.skeletonDataAsset == null)
		{
			Debug.LogError("SkeletonDataAsset is missing!", this);
			yield break;
		}
		string text = Application.streamingAssetsPath;
		if (!string.IsNullOrEmpty(this.textureFolder))
		{
			text = Path.Combine(Application.streamingAssetsPath, this.textureFolder);
		}
		component.CustomMaterialOverride.Clear();
		foreach (AtlasAssetBase atlasAssetBase in component.skeletonDataAsset.atlasAssets)
		{
			if (!(atlasAssetBase == null))
			{
				foreach (Material material in atlasAssetBase.Materials)
				{
					this.TryReplaceMaterial(component, material, text);
				}
			}
		}
		component.LateUpdate();
		yield break;
	}

	// Token: 0x060009DC RID: 2524 RVA: 0x000289B8 File Offset: 0x00026BB8
	private void TryReplaceMaterial(SkeletonRenderer skeletonRenderer, Material originalMat, string searchDirectory)
	{
		if (originalMat == null || originalMat.mainTexture == null)
		{
			return;
		}
		string name = originalMat.mainTexture.name;
		string text = Path.Combine(searchDirectory, name + ".png");
		string text2 = Path.Combine(searchDirectory, name + ".jpg");
		string text3 = null;
		if (File.Exists(text))
		{
			text3 = text;
		}
		else if (File.Exists(text2))
		{
			text3 = text2;
		}
		if (!string.IsNullOrEmpty(text3))
		{
			byte[] array = File.ReadAllBytes(text3);
			Texture2D texture2D = new Texture2D(2, 2, TextureFormat.RGBA32, false);
			if (texture2D.LoadImage(array))
			{
				texture2D.name = name;
				texture2D.filterMode = originalMat.mainTexture.filterMode;
				texture2D.wrapMode = originalMat.mainTexture.wrapMode;
				this.createdTextures.Add(texture2D);
				Material material = new Material(originalMat);
				material.mainTexture = texture2D;
				skeletonRenderer.CustomMaterialOverride[originalMat] = material;
				Debug.Log(string.Concat(new string[] { "[SpineOverrider] Loaded '", name, "' from folder '", this.textureFolder, "'" }));
			}
		}
	}

	// Token: 0x060009DD RID: 2525 RVA: 0x00028AE0 File Offset: 0x00026CE0
	private void OnDestroy()
	{
		foreach (Texture2D texture2D in this.createdTextures)
		{
			if (texture2D != null)
			{
				Object.Destroy(texture2D);
			}
		}
		this.createdTextures.Clear();
	}

	// Token: 0x04000871 RID: 2161
	[Tooltip("The subfolder inside StreamingAssets to look for textures. Leave empty to use root StreamingAssets.")]
	public string textureFolder;

	// Token: 0x04000872 RID: 2162
	private List<Texture2D> createdTextures = new List<Texture2D>();
}
