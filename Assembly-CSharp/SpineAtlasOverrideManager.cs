using System;
using System.Collections.Generic;
using System.IO;
using Spine;
using Spine.Unity;
using UnityEngine;

// Token: 0x02000178 RID: 376
[DefaultExecutionOrder(-10000)]
public class SpineAtlasOverrideManager : MonoBehaviour
{
	// Token: 0x060009CF RID: 2511 RVA: 0x0002829C File Offset: 0x0002649C
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStatics()
	{
		SpineAtlasOverrideManager.s_hasAlreadyRun = false;
	}

	// Token: 0x060009D0 RID: 2512 RVA: 0x000282A4 File Offset: 0x000264A4
	private void Awake()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (SpineAtlasOverrideManager.s_hasAlreadyRun)
		{
			return;
		}
		SpineAtlasOverrideManager.s_hasAlreadyRun = true;
		this.ClearCaches();
		this.ApplySharedExplicits();
		foreach (SpineAtlasOverrideManager.Puppet puppet in this._puppets)
		{
			this.Apply(puppet);
		}
	}

	// Token: 0x060009D1 RID: 2513 RVA: 0x0002831C File Offset: 0x0002651C
	private void ClearCaches()
	{
		foreach (SpineAtlasOverrideManager.Puppet puppet in this._puppets)
		{
			if (!(puppet.skeletonData == null))
			{
				AtlasAssetBase[] atlasAssets = puppet.skeletonData.atlasAssets;
				for (int i = 0; i < atlasAssets.Length; i++)
				{
					SpineAtlasAsset spineAtlasAsset = atlasAssets[i] as SpineAtlasAsset;
					if (spineAtlasAsset != null)
					{
						spineAtlasAsset.Clear();
					}
				}
				puppet.skeletonData.Clear();
			}
		}
	}

	// Token: 0x060009D2 RID: 2514 RVA: 0x000283B0 File Offset: 0x000265B0
	private void ApplySharedExplicits()
	{
		HashSet<AtlasPage> hashSet = new HashSet<AtlasPage>();
		foreach (SpineAtlasOverrideManager.Puppet puppet in this._puppets)
		{
			if (!(puppet.skeletonData == null))
			{
				AtlasAssetBase[] atlasAssets = puppet.skeletonData.atlasAssets;
				for (int i = 0; i < atlasAssets.Length; i++)
				{
					SpineAtlasAsset spineAtlasAsset = atlasAssets[i] as SpineAtlasAsset;
					if (spineAtlasAsset != null && !(spineAtlasAsset == null))
					{
						Atlas atlas = spineAtlasAsset.GetAtlas(false);
						if (atlas != null && atlas.Pages != null)
						{
							foreach (AtlasPage atlasPage in atlas.Pages)
							{
								if (hashSet.Add(atlasPage) && atlasPage.name.StartsWith("Explicits_", StringComparison.Ordinal))
								{
									this.OverridePage(atlasPage, "SpinePuppet_Explicits");
								}
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x060009D3 RID: 2515 RVA: 0x000284D8 File Offset: 0x000266D8
	private void Apply(SpineAtlasOverrideManager.Puppet puppet)
	{
		SkeletonDataAsset skeletonData = puppet.skeletonData;
		if (skeletonData == null)
		{
			return;
		}
		if (!SpineAtlasOverrideManager.FolderHasAnyOverride(puppet.folderName))
		{
			return;
		}
		AtlasAssetBase[] atlasAssets = skeletonData.atlasAssets;
		for (int i = 0; i < atlasAssets.Length; i++)
		{
			SpineAtlasAsset spineAtlasAsset = atlasAssets[i] as SpineAtlasAsset;
			if (spineAtlasAsset != null && !(spineAtlasAsset == null))
			{
				Atlas atlas = spineAtlasAsset.GetAtlas(false);
				if (atlas != null && atlas.Pages != null)
				{
					foreach (AtlasPage atlasPage in atlas.Pages)
					{
						this.OverridePage(atlasPage, puppet.folderName);
					}
				}
			}
		}
	}

	// Token: 0x060009D4 RID: 2516 RVA: 0x00028594 File Offset: 0x00026794
	private void OverridePage(AtlasPage page, string folderName)
	{
		Material material = page.rendererObject as Material;
		if (material == null || material == null || material.mainTexture == null)
		{
			return;
		}
		string name = material.mainTexture.name;
		string text;
		if (!SpineAtlasOverrideManager.TryFindReplacement(folderName, name, out text))
		{
			return;
		}
		Texture2D texture2D;
		if (!SpineAtlasOverrideManager.TryLoadTexture(text, page, out texture2D))
		{
			return;
		}
		texture2D.name = name;
		texture2D.filterMode = material.mainTexture.filterMode;
		texture2D.wrapMode = material.mainTexture.wrapMode;
		page.rendererObject = new Material(material)
		{
			mainTexture = texture2D
		};
		Debug.Log(string.Concat(new string[]
		{
			"[SpineAtlasOverride] Replaced '",
			name,
			"' with '",
			Path.GetFileName(text),
			"' from '",
			folderName,
			"'"
		}));
	}

	// Token: 0x060009D5 RID: 2517 RVA: 0x00028670 File Offset: 0x00026870
	private static bool TryLoadTexture(string path, AtlasPage page, out Texture2D texture)
	{
		texture = null;
		byte[] array;
		try
		{
			array = File.ReadAllBytes(path);
		}
		catch (Exception ex)
		{
			Debug.LogError("[SpineAtlasOverride] Failed to read '" + path + "': " + ex.Message);
			return false;
		}
		if (SpineAtlasOverrideManager.IsBc7(path))
		{
			string text;
			if (BC7Page.TryCreateTexture(array, out texture, out text))
			{
				return true;
			}
			Debug.LogError(string.Concat(new string[] { "[SpineAtlasOverride] Skipped '", path, "': ", text, ". Keeping the built-in page." }));
			return false;
		}
		else
		{
			Texture2D texture2D = new Texture2D(2, 2, TextureFormat.RGBA32, false);
			if (!texture2D.LoadImage(array))
			{
				Object.Destroy(texture2D);
				Debug.LogError("[SpineAtlasOverride] '" + path + "' is not a valid image. Keeping the built-in page.");
				return false;
			}
			if (page.width > 0 && page.height > 0 && (texture2D.width != page.width || texture2D.height != page.height))
			{
				Debug.LogWarning(string.Format("[SpineAtlasOverride] Skipped '{0}': image is {1}x{2} ", path, texture2D.width, texture2D.height) + string.Format("but page '{0}' is {1}x{2}. Keeping the built-in page.", page.name, page.width, page.height));
				Object.Destroy(texture2D);
				return false;
			}
			texture = texture2D;
			return true;
		}
		bool flag;
		return flag;
	}

	// Token: 0x060009D6 RID: 2518 RVA: 0x000287C4 File Offset: 0x000269C4
	private static bool IsBc7(string path)
	{
		return Path.GetExtension(path).Equals(".bc7", StringComparison.OrdinalIgnoreCase);
	}

	// Token: 0x060009D7 RID: 2519 RVA: 0x000287D8 File Offset: 0x000269D8
	private static bool FolderHasAnyOverride(string folderName)
	{
		string text = (string.IsNullOrEmpty(folderName) ? Application.streamingAssetsPath : Path.Combine(Application.streamingAssetsPath, folderName));
		if (!Directory.Exists(text))
		{
			return false;
		}
		foreach (string text2 in Directory.EnumerateFiles(text, "*", SearchOption.TopDirectoryOnly))
		{
			string extension = Path.GetExtension(text2);
			if (extension.Equals(".png", StringComparison.OrdinalIgnoreCase) || extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase) || extension.Equals(".bc7", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060009D8 RID: 2520 RVA: 0x00028880 File Offset: 0x00026A80
	private static bool TryFindReplacement(string folderName, string textureName, out string path)
	{
		string text = (string.IsNullOrEmpty(folderName) ? Application.streamingAssetsPath : Path.Combine(Application.streamingAssetsPath, folderName));
		path = Path.Combine(text, textureName + ".png");
		if (File.Exists(path))
		{
			return true;
		}
		path = Path.Combine(text, textureName + ".jpg");
		if (File.Exists(path))
		{
			return true;
		}
		path = Path.Combine(text, textureName + ".bc7");
		return File.Exists(path);
	}

	// Token: 0x0400086F RID: 2159
	[SerializeField]
	private List<SpineAtlasOverrideManager.Puppet> _puppets = new List<SpineAtlasOverrideManager.Puppet>();

	// Token: 0x04000870 RID: 2160
	private static bool s_hasAlreadyRun;

	// Token: 0x02000282 RID: 642
	[Serializable]
	public struct Puppet
	{
		// Token: 0x04000BE5 RID: 3045
		public SkeletonDataAsset skeletonData;

		// Token: 0x04000BE6 RID: 3046
		[Tooltip("Folder inside StreamingAssets, e.g. SpinePuppet_ParasiteMass")]
		public string folderName;
	}
}
