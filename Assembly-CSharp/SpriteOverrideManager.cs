using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Token: 0x0200017C RID: 380
[DefaultExecutionOrder(-10000)]
public class SpriteOverrideManager : MonoBehaviour
{
	// Token: 0x060009E3 RID: 2531 RVA: 0x00028E2E File Offset: 0x0002702E
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStatics()
	{
		SpriteOverrideManager.s_hasAlreadyRun = false;
		SpriteOverrideManager.s_loaded = false;
		SpriteOverrideManager.s_textures.Clear();
		SpriteOverrideManager.s_built.Clear();
		SpriteOverrideManager.s_cache.Clear();
		SpriteOverrideManager.s_rejected.Clear();
		SpriteOverrideManager.s_roundedSizes.Clear();
	}

	// Token: 0x060009E4 RID: 2532 RVA: 0x00028E70 File Offset: 0x00027070
	private void Awake()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (SpriteOverrideManager.s_hasAlreadyRun)
		{
			return;
		}
		SpriteOverrideManager.s_hasAlreadyRun = true;
		SpriteOverrideManager.LoadTextures();
		if (SpriteOverrideManager.s_textures.Count == 0)
		{
			return;
		}
		SceneManager.sceneLoaded -= SpriteOverrideManager.OnSceneLoaded;
		SceneManager.sceneLoaded += SpriteOverrideManager.OnSceneLoaded;
		SpriteOverrideManager.ApplyToLoadedObjects();
	}

	// Token: 0x060009E5 RID: 2533 RVA: 0x00028ECC File Offset: 0x000270CC
	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		SpriteOverrideManager.ApplyToLoadedObjects();
	}

	// Token: 0x060009E6 RID: 2534 RVA: 0x00028ED4 File Offset: 0x000270D4
	public static Sprite Get(Sprite original)
	{
		if (original == null)
		{
			return null;
		}
		if (SpriteOverrideManager.s_built.Contains(original))
		{
			return original;
		}
		if (!SpriteOverrideManager.s_loaded)
		{
			SpriteOverrideManager.LoadTextures();
		}
		if (SpriteOverrideManager.s_textures.Count == 0)
		{
			return original;
		}
		Texture2D texture2D;
		if (!SpriteOverrideManager.TryGetTexture(original, out texture2D))
		{
			return original;
		}
		string[] array = new string[11];
		array[0] = original.name;
		array[1] = "|";
		array[2] = original.rect.width.ToString();
		array[3] = "x";
		array[4] = original.rect.height.ToString();
		array[5] = "|";
		array[6] = original.pixelsPerUnit.ToString("R");
		array[7] = "|";
		int num = 8;
		Vector2 vector = original.pivot;
		array[num] = vector.x.ToString("R");
		array[9] = ",";
		int num2 = 10;
		vector = original.pivot;
		array[num2] = vector.y.ToString("R");
		string text = string.Concat(array);
		Sprite sprite;
		if (SpriteOverrideManager.s_cache.TryGetValue(text, out sprite) && sprite != null)
		{
			return sprite;
		}
		Sprite sprite2 = SpriteOverrideManager.Build(original, texture2D);
		if (sprite2 == null)
		{
			return original;
		}
		SpriteOverrideManager.s_cache[text] = sprite2;
		SpriteOverrideManager.s_built.Add(sprite2);
		Debug.Log("[SpriteOverride] Replaced '" + original.name + "' from 'UIOverrides'");
		return sprite2;
	}

	// Token: 0x060009E7 RID: 2535 RVA: 0x00029048 File Offset: 0x00027248
	private static bool TryGetTexture(Sprite original, out Texture2D texture)
	{
		if (SpriteOverrideManager.s_textures.TryGetValue(original.name, out texture))
		{
			return true;
		}
		if (original.texture != null && SpriteOverrideManager.s_textures.TryGetValue(original.texture.name, out texture))
		{
			return true;
		}
		texture = null;
		return false;
	}

	// Token: 0x060009E8 RID: 2536 RVA: 0x00029098 File Offset: 0x00027298
	private static Sprite Build(Sprite original, Texture2D texture)
	{
		Rect rect = original.rect;
		if (rect.width <= 0f || rect.height <= 0f)
		{
			return null;
		}
		int num = Mathf.RoundToInt(rect.width);
		int num2 = Mathf.RoundToInt(rect.height);
		bool flag = texture.width == num && texture.height == num2;
		if (!flag && SpriteOverrideManager.s_roundedSizes.Contains(texture.name))
		{
			flag = texture.width == BC7Page.RoundTo4(num) && texture.height == BC7Page.RoundTo4(num2);
		}
		if (!flag)
		{
			if (SpriteOverrideManager.s_rejected.Add(texture.name))
			{
				Debug.LogWarning(string.Concat(new string[]
				{
					"[SpriteOverride] Skipped '",
					texture.name,
					"': override is ",
					string.Format("{0}x{1} but the sprite is {2}x{3}. ", new object[] { texture.width, texture.height, num, num2 }),
					"Keeping the built-in sprite."
				}));
			}
			return null;
		}
		float num3 = (float)texture.width / rect.width;
		float num4 = (float)texture.height / rect.height;
		Vector2 vector = new Vector2(original.pivot.x / rect.width, original.pivot.y / rect.height);
		Vector4 vector2 = new Vector4(original.border.x * num3, original.border.y * num4, original.border.z * num3, original.border.w * num4);
		Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, (float)texture.width, (float)texture.height), vector, original.pixelsPerUnit * num3, 0U, SpriteMeshType.FullRect, vector2);
		sprite.name = original.name;
		return sprite;
	}

	// Token: 0x060009E9 RID: 2537 RVA: 0x00029288 File Offset: 0x00027488
	private static void LoadTextures()
	{
		SpriteOverrideManager.s_loaded = true;
		SpriteOverrideManager.s_textures.Clear();
		SpriteOverrideManager.s_built.Clear();
		SpriteOverrideManager.s_cache.Clear();
		SpriteOverrideManager.s_rejected.Clear();
		SpriteOverrideManager.s_roundedSizes.Clear();
		string text = Path.Combine(Application.streamingAssetsPath, "UIOverrides");
		if (!Directory.Exists(text))
		{
			return;
		}
		List<string> list = new List<string>(Directory.EnumerateFiles(text, "*", SearchOption.TopDirectoryOnly));
		list.Sort(delegate(string a, string b)
		{
			int num = SpriteOverrideManager.IsBc7(a).CompareTo(SpriteOverrideManager.IsBc7(b));
			if (num == 0)
			{
				return string.CompareOrdinal(a, b);
			}
			return -num;
		});
		foreach (string text2 in list)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text2);
			Texture2D texture2D;
			if (SpriteOverrideManager.IsBc7(text2))
			{
				if (!SpriteOverrideManager.TryLoadBc7(text2, out texture2D))
				{
					continue;
				}
			}
			else if (!SpriteOverrideManager.IsImage(text2) || !SpriteOverrideManager.TryLoadImage(text2, out texture2D))
			{
				continue;
			}
			texture2D.name = fileNameWithoutExtension;
			texture2D.filterMode = FilterMode.Bilinear;
			texture2D.wrapMode = TextureWrapMode.Clamp;
			if (SpriteOverrideManager.IsBc7(text2))
			{
				SpriteOverrideManager.s_roundedSizes.Add(fileNameWithoutExtension);
			}
			else
			{
				SpriteOverrideManager.s_roundedSizes.Remove(fileNameWithoutExtension);
			}
			Texture2D texture2D2;
			if (SpriteOverrideManager.s_textures.TryGetValue(fileNameWithoutExtension, out texture2D2) && texture2D2 != texture2D)
			{
				Object.Destroy(texture2D2);
				Debug.Log(string.Concat(new string[]
				{
					"[SpriteOverride] '",
					fileNameWithoutExtension,
					"' loaded from '",
					Path.GetFileName(text2),
					"' (overrides the shipped .bc7)."
				}));
			}
			else
			{
				Debug.Log(string.Concat(new string[]
				{
					"[SpriteOverride] Loaded '",
					fileNameWithoutExtension,
					"' from '",
					Path.GetFileName(text2),
					"'."
				}));
			}
			SpriteOverrideManager.s_textures[fileNameWithoutExtension] = texture2D;
		}
	}

	// Token: 0x060009EA RID: 2538 RVA: 0x00029474 File Offset: 0x00027674
	private static bool IsBc7(string path)
	{
		return Path.GetExtension(path).Equals(".bc7", StringComparison.OrdinalIgnoreCase);
	}

	// Token: 0x060009EB RID: 2539 RVA: 0x00029488 File Offset: 0x00027688
	private static bool IsImage(string path)
	{
		string extension = Path.GetExtension(path);
		return extension.Equals(".png", StringComparison.OrdinalIgnoreCase) || extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase);
	}

	// Token: 0x060009EC RID: 2540 RVA: 0x000294B8 File Offset: 0x000276B8
	private static bool TryLoadBc7(string path, out Texture2D texture)
	{
		texture = null;
		byte[] array;
		try
		{
			array = File.ReadAllBytes(path);
		}
		catch (Exception ex)
		{
			Debug.LogError("[SpriteOverride] Failed to read '" + path + "': " + ex.Message);
			return false;
		}
		string text;
		if (BC7Page.TryCreateTexture(array, out texture, out text))
		{
			return true;
		}
		Debug.LogError(string.Concat(new string[] { "[SpriteOverride] Skipped '", path, "': ", text, ". Keeping the built-in sprite." }));
		return false;
	}

	// Token: 0x060009ED RID: 2541 RVA: 0x00029544 File Offset: 0x00027744
	private static bool TryLoadImage(string path, out Texture2D texture)
	{
		texture = null;
		byte[] array;
		try
		{
			array = File.ReadAllBytes(path);
		}
		catch (Exception ex)
		{
			Debug.LogError("[SpriteOverride] Failed to read '" + path + "': " + ex.Message);
			return false;
		}
		Texture2D texture2D = new Texture2D(2, 2, TextureFormat.RGBA32, false);
		if (!texture2D.LoadImage(array))
		{
			Object.Destroy(texture2D);
			Debug.LogError("[SpriteOverride] '" + path + "' is not a valid image.");
			return false;
		}
		texture = texture2D;
		return true;
	}

	// Token: 0x060009EE RID: 2542 RVA: 0x000295C4 File Offset: 0x000277C4
	private static void ApplyToLoadedObjects()
	{
		if (!SpriteOverrideManager.s_loaded)
		{
			SpriteOverrideManager.LoadTextures();
		}
		if (SpriteOverrideManager.s_textures.Count == 0)
		{
			return;
		}
		int num = 0;
		foreach (SpriteRenderer spriteRenderer in SpriteOverrideManager.FindAll<SpriteRenderer>())
		{
			Sprite sprite = spriteRenderer.sprite;
			if (!(sprite == null))
			{
				Sprite sprite2 = SpriteOverrideManager.Get(sprite);
				if (!(sprite2 == sprite))
				{
					spriteRenderer.sprite = sprite2;
					num++;
				}
			}
		}
		foreach (Image image in SpriteOverrideManager.FindAll<Image>())
		{
			Sprite sprite3 = image.sprite;
			if (!(sprite3 == null))
			{
				Sprite sprite4 = SpriteOverrideManager.Get(sprite3);
				if (!(sprite4 == sprite3))
				{
					image.sprite = sprite4;
					num++;
				}
			}
		}
		if (num > 0)
		{
			Debug.Log(string.Format("[SpriteOverride] Applied {0} sprite override(s) in '{1}'.", num, SceneManager.GetActiveScene().name));
		}
	}

	// Token: 0x060009EF RID: 2543 RVA: 0x000296E8 File Offset: 0x000278E8
	private static IEnumerable<T> FindAll<T>() where T : Component
	{
		foreach (T t in Resources.FindObjectsOfTypeAll<T>())
		{
			if (!(t == null))
			{
				GameObject gameObject = t.gameObject;
				if (!(gameObject == null) && gameObject.scene.IsValid())
				{
					yield return t;
				}
			}
		}
		T[] array = null;
		yield break;
	}

	// Token: 0x04000878 RID: 2168
	public const string FolderName = "UIOverrides";

	// Token: 0x04000879 RID: 2169
	private static bool s_hasAlreadyRun;

	// Token: 0x0400087A RID: 2170
	private static bool s_loaded;

	// Token: 0x0400087B RID: 2171
	private static readonly Dictionary<string, Texture2D> s_textures = new Dictionary<string, Texture2D>(StringComparer.OrdinalIgnoreCase);

	// Token: 0x0400087C RID: 2172
	private static readonly HashSet<Sprite> s_built = new HashSet<Sprite>();

	// Token: 0x0400087D RID: 2173
	private static readonly Dictionary<string, Sprite> s_cache = new Dictionary<string, Sprite>();

	// Token: 0x0400087E RID: 2174
	private static readonly HashSet<string> s_rejected = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	// Token: 0x0400087F RID: 2175
	private static readonly HashSet<string> s_roundedSizes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
}
