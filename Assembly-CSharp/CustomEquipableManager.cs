using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Spine;
using Spine.Unity;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200004D RID: 77
[DefaultExecutionOrder(-9000)]
public class CustomEquipableManager : MonoBehaviour
{
	// Token: 0x06000262 RID: 610 RVA: 0x0000C579 File Offset: 0x0000A779
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStatics()
	{
		CustomEquipableManager.s_hasAlreadyRun = false;
	}

	// Token: 0x06000263 RID: 611 RVA: 0x0000C584 File Offset: 0x0000A784
	private void Awake()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (CustomEquipableManager.s_hasAlreadyRun)
		{
			return;
		}
		CustomEquipableManager.s_hasAlreadyRun = true;
		if (this._mainCharacterSkeletonData == null || this._customEquipables == null)
		{
			Debug.LogError("[CustomEquipable] Missing skeleton/list references; custom pieces are disabled.", this);
			return;
		}
		this._customEquipables.SetMutable(true);
		this._customEquipables.Clear();
		SkeletonData skeletonData;
		try
		{
			skeletonData = this._mainCharacterSkeletonData.GetSkeletonData(false);
		}
		catch (Exception ex)
		{
			Debug.LogException(ex, this);
			return;
		}
		if (skeletonData == null)
		{
			Debug.LogError("[CustomEquipable] Could not load MainCharacter skeleton data.", this);
			return;
		}
		CustomEquipableManager.RemoveOldCustomSkins(skeletonData);
		string text = Path.Combine(Application.persistentDataPath, "CustomPieces");
		string text2 = Path.Combine(Application.streamingAssetsPath, "Modding", "Templates");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Custom pieces");
		stringBuilder.AppendLine("=============");
		stringBuilder.AppendLine("Custom folder: " + text);
		stringBuilder.AppendLine("Template pack: " + text2);
		stringBuilder.AppendLine();
		List<CustomEquipableManager.TemplateInfo> list;
		try
		{
			list = this.BuildTemplateInfos(skeletonData, stringBuilder);
		}
		catch (Exception ex2)
		{
			stringBuilder.AppendLine(string.Format("Failed to build template infos: {0}", ex2));
			CustomEquipableManager.WriteLog(text, stringBuilder);
			Debug.LogException(ex2, this);
			return;
		}
		if (list.Count == 0)
		{
			stringBuilder.AppendLine("No usable templates; nothing to load.");
			CustomEquipableManager.WriteLog(text, stringBuilder);
			return;
		}
		this.EnsureCustomPiecesTree(text, list, stringBuilder);
		int num = 0;
		int num2 = 0;
		try
		{
			this.Scan(text, list, skeletonData, stringBuilder, ref num, ref num2);
		}
		catch (Exception ex3)
		{
			stringBuilder.AppendLine(string.Format("Failed while scanning: {0}", ex3));
			Debug.LogException(ex3, this);
		}
		stringBuilder.AppendLine();
		stringBuilder.AppendLine(string.Format("Loaded {0} custom piece(s), skipped {1} file(s).", num, num2));
		CustomEquipableManager.WriteLog(text, stringBuilder);
		Debug.Log(string.Format("[CustomEquipable] Loaded {0} custom piece(s), skipped {1}. ", num, num2) + "Log: " + Path.Combine(text, "CustomPieces.log"));
	}

	// Token: 0x06000264 RID: 612 RVA: 0x0000C79C File Offset: 0x0000A99C
	private static void RemoveOldCustomSkins(SkeletonData skeletonData)
	{
		if (((skeletonData != null) ? skeletonData.Skins : null) == null)
		{
			return;
		}
		for (int i = skeletonData.Skins.Count - 1; i >= 0; i--)
		{
			Skin skin = skeletonData.Skins.Items[i];
			if (skin != null && skin.Name.StartsWith("CustomPiece_", StringComparison.Ordinal))
			{
				skeletonData.Skins.RemoveAt(i);
			}
		}
	}

	// Token: 0x06000265 RID: 613 RVA: 0x0000C800 File Offset: 0x0000AA00
	private List<CustomEquipableManager.TemplateInfo> BuildTemplateInfos(SkeletonData skeletonData, StringBuilder log)
	{
		List<CustomEquipableManager.TemplateInfo> list = new List<CustomEquipableManager.TemplateInfo>();
		if (this._templates == null || this._templates.Count == 0)
		{
			log.AppendLine("No templates assigned on CustomEquipableManager.");
			return list;
		}
		foreach (EquipablePart equipablePart in this._templates)
		{
			if (equipablePart == null)
			{
				log.AppendLine("Skipping null template entry.");
			}
			else
			{
				string tabFolderName = CustomEquipableManager.GetTabFolderName(equipablePart);
				string templateFolderName = CustomEquipableManager.GetTemplateFolderName(equipablePart);
				if (string.IsNullOrEmpty(tabFolderName) || string.IsNullOrEmpty(templateFolderName))
				{
					log.AppendLine("Skipping " + equipablePart.name + ": could not derive folder names.");
				}
				else if (equipablePart.typeVariants == null || equipablePart.typeVariants.Count == 0)
				{
					log.AppendLine("Skipping " + equipablePart.name + ": no type variants.");
				}
				else
				{
					EquipablePartTypeVariant equipablePartTypeVariant = equipablePart.typeVariants[0];
					if (equipablePartTypeVariant.textureVariants == null || equipablePartTypeVariant.textureVariants.Count == 0)
					{
						log.AppendLine("Skipping " + equipablePart.name + ": no texture variants.");
					}
					else
					{
						EquipablePartTextureVariant equipablePartTextureVariant = equipablePartTypeVariant.textureVariants[0];
						if (equipablePartTextureVariant.partNames == null || equipablePartTextureVariant.partNames.Count == 0)
						{
							log.AppendLine("Skipping " + equipablePart.name + ": no part names.");
						}
						else
						{
							List<Skin> list2 = new List<Skin>();
							bool flag = false;
							foreach (StringSO stringSO in equipablePartTextureVariant.partNames)
							{
								if (stringSO == null)
								{
									log.AppendLine("Skipping " + equipablePart.name + ": null part name.");
									flag = true;
									break;
								}
								Skin skin = skeletonData.FindSkin(stringSO.value);
								if (skin == null)
								{
									log.AppendLine(string.Concat(new string[] { "Skipping ", equipablePart.name, ": skin '", stringSO.value, "' not found." }));
									flag = true;
									break;
								}
								list2.Add(skin);
							}
							if (!flag)
							{
								HashSet<AtlasPage> hashSet = new HashSet<AtlasPage>();
								foreach (Skin skin2 in list2)
								{
									foreach (Skin.SkinEntry skinEntry in skin2.Attachments)
									{
										IHasTextureRegion hasTextureRegion = skinEntry.Attachment as IHasTextureRegion;
										if (hasTextureRegion != null)
										{
											AtlasRegion atlasRegion = hasTextureRegion.Region as AtlasRegion;
											if (atlasRegion != null && atlasRegion.page != null)
											{
												hashSet.Add(atlasRegion.page);
											}
										}
									}
								}
								AtlasPage atlasPage = null;
								int num = 0;
								foreach (AtlasPage atlasPage2 in hashSet)
								{
									if (atlasPage2.name != null && atlasPage2.name.StartsWith("Mod_", StringComparison.OrdinalIgnoreCase))
									{
										atlasPage = atlasPage2;
										num++;
									}
								}
								if (num != 1)
								{
									log.AppendLine("Skipping " + equipablePart.name + ": expected exactly one Mod_ atlas page, " + string.Format("found {0} ({1}).", num, string.Join(", ", hashSet.Select<AtlasPage, string>((AtlasPage p) => p.name))));
								}
								else
								{
									Material material = atlasPage.rendererObject as Material;
									if (material == null)
									{
										log.AppendLine("Skipping " + equipablePart.name + ": atlas page has no material.");
									}
									else
									{
										list.Add(new CustomEquipableManager.TemplateInfo
										{
											template = equipablePart,
											tabName = tabFolderName,
											templateName = templateFolderName,
											stateSkins = list2,
											page = atlasPage,
											material = material,
											width = atlasPage.width,
											height = atlasPage.height
										});
										log.AppendLine(string.Concat(new string[]
										{
											"Template ready: ",
											tabFolderName,
											"/",
											templateFolderName,
											" ",
											string.Format("({0} {1}x{2}, {3} state(s), ", new object[] { atlasPage.name, atlasPage.width, atlasPage.height, list2.Count }),
											string.Format("{0} page(s)).", hashSet.Count)
										}));
										if (hashSet.Count > 1)
										{
											log.AppendLine("  note: only " + atlasPage.name + " is replaced; " + string.Format("{0} base page(s) stay vanilla.", hashSet.Count - 1));
										}
									}
								}
							}
						}
					}
				}
			}
		}
		return list;
	}

	// Token: 0x06000266 RID: 614 RVA: 0x0000CD90 File Offset: 0x0000AF90
	private void EnsureCustomPiecesTree(string root, List<CustomEquipableManager.TemplateInfo> infos, StringBuilder log)
	{
		if (Directory.Exists(root))
		{
			log.AppendLine("CustomPieces tree already exists; leaving it untouched.");
			return;
		}
		try
		{
			Directory.CreateDirectory(root);
			foreach (CustomEquipableManager.TemplateInfo templateInfo in infos)
			{
				Directory.CreateDirectory(Path.Combine(root, templateInfo.tabName, templateInfo.templateName));
			}
			log.AppendLine("Created CustomPieces tree.");
		}
		catch (Exception ex)
		{
			log.AppendLine("Failed to create CustomPieces tree: " + ex.Message);
			Debug.LogException(ex, this);
		}
	}

	// Token: 0x06000267 RID: 615 RVA: 0x0000CE48 File Offset: 0x0000B048
	private void Scan(string root, List<CustomEquipableManager.TemplateInfo> infos, SkeletonData skeletonData, StringBuilder log, ref int loaded, ref int skipped)
	{
		if (!Directory.Exists(root))
		{
			log.AppendLine("CustomPieces root does not exist.");
			return;
		}
		Dictionary<string, CustomEquipableManager.TemplateInfo> dictionary = new Dictionary<string, CustomEquipableManager.TemplateInfo>(StringComparer.OrdinalIgnoreCase);
		foreach (CustomEquipableManager.TemplateInfo templateInfo in infos)
		{
			dictionary[templateInfo.tabName + "/" + templateInfo.templateName] = templateInfo;
		}
		HashSet<CustomEquipableManager.TemplateInfo> hashSet = new HashSet<CustomEquipableManager.TemplateInfo>();
		foreach (string text in Directory.EnumerateFiles(root, "*", SearchOption.TopDirectoryOnly))
		{
			string fileName = Path.GetFileName(text);
			if (!string.Equals(fileName, "README.txt", StringComparison.OrdinalIgnoreCase) && !string.Equals(fileName, "CustomPieces.log", StringComparison.OrdinalIgnoreCase))
			{
				log.AppendLine("Ignoring misplaced file in CustomPieces root: " + fileName);
			}
		}
		foreach (string text2 in Directory.EnumerateDirectories(root))
		{
			string fileName2 = Path.GetFileName(text2);
			foreach (string text3 in Directory.EnumerateFiles(text2, "*", SearchOption.TopDirectoryOnly))
			{
				log.AppendLine("Ignoring misplaced file (not inside a template folder): " + fileName2 + "/" + Path.GetFileName(text3));
			}
			foreach (string text4 in Directory.EnumerateDirectories(text2))
			{
				string fileName3 = Path.GetFileName(text4);
				CustomEquipableManager.TemplateInfo templateInfo2;
				if (!dictionary.TryGetValue(fileName2 + "/" + fileName3, out templateInfo2))
				{
					log.AppendLine("Ignoring unknown template folder: " + fileName2 + "/" + fileName3);
				}
				else if (!hashSet.Add(templateInfo2))
				{
					log.AppendLine("Ignoring duplicate template folder (case variant): " + fileName2 + "/" + fileName3);
				}
				else
				{
					foreach (string text5 in Directory.EnumerateDirectories(text4))
					{
						log.AppendLine(string.Concat(new string[]
						{
							"Ignoring nested folder: ",
							fileName2,
							"/",
							fileName3,
							"/",
							Path.GetFileName(text5)
						}));
					}
					foreach (string text6 in Directory.EnumerateFiles(text4, "*", SearchOption.TopDirectoryOnly))
					{
						string fileName4 = Path.GetFileName(text6);
						if (!string.Equals(fileName4, "README.txt", StringComparison.OrdinalIgnoreCase))
						{
							if (!CustomEquipableManager.IsPng(text6))
							{
								log.AppendLine(string.Concat(new string[] { "Ignoring non-PNG file: ", fileName2, "/", fileName3, "/", fileName4 }));
								skipped++;
							}
							else if (this.TryCreateCustomPiece(templateInfo2, text6, skeletonData, log))
							{
								loaded++;
							}
							else
							{
								skipped++;
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x06000268 RID: 616 RVA: 0x0000D244 File Offset: 0x0000B444
	private bool TryCreateCustomPiece(CustomEquipableManager.TemplateInfo info, string file, SkeletonData skeletonData, StringBuilder log)
	{
		string text = Path.Combine(info.tabName, info.templateName, Path.GetFileName(file));
		byte[] array;
		try
		{
			array = File.ReadAllBytes(file);
		}
		catch (Exception ex)
		{
			log.AppendLine("SKIP " + text + ": could not read file: " + ex.Message);
			return false;
		}
		Texture2D texture2D = new Texture2D(2, 2, TextureFormat.RGBA32, false);
		bool flag;
		try
		{
			flag = texture2D.LoadImage(array);
		}
		catch (Exception ex2)
		{
			log.AppendLine("SKIP " + text + ": could not decode image: " + ex2.Message);
			Object.Destroy(texture2D);
			return false;
		}
		if (!flag)
		{
			log.AppendLine("SKIP " + text + ": not a readable image.");
			Object.Destroy(texture2D);
			return false;
		}
		if (texture2D.width != info.width || texture2D.height != info.height)
		{
			log.AppendLine(string.Format("SKIP {0}: expected {1}x{2}, ", text, info.width, info.height) + string.Format("got {0}x{1}.", texture2D.width, texture2D.height));
			Object.Destroy(texture2D);
			return false;
		}
		List<Skin> list = new List<Skin>();
		Material material = null;
		bool flag2;
		try
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(file);
			string text2 = CustomEquipableManager.BuildInternalName(info, fileNameWithoutExtension);
			string text3 = "CustomPiece_" + CustomEquipableManager.SanitizeForName(string.Concat(new string[] { info.tabName, "_", info.templateName, "_", fileNameWithoutExtension }), false);
			texture2D.name = text2 + "_Texture";
			texture2D.filterMode = ((info.page.minFilter == TextureFilter.Linear) ? FilterMode.Bilinear : FilterMode.Point);
			texture2D.wrapMode = ((info.page.uWrap == TextureWrap.Repeat) ? TextureWrapMode.Repeat : TextureWrapMode.Clamp);
			texture2D.Apply(false, true);
			material = new Material(info.material)
			{
				name = text2 + "_Material"
			};
			material.mainTexture = texture2D;
			AtlasPage atlasPage = new AtlasPage
			{
				name = text2 + "_Page",
				width = info.width,
				height = info.height,
				format = info.page.format,
				minFilter = info.page.minFilter,
				magFilter = info.page.magFilter,
				uWrap = info.page.uWrap,
				vWrap = info.page.vWrap,
				pma = info.page.pma,
				rendererObject = material
			};
			List<StringSO> list2 = new List<StringSO>();
			for (int i = 0; i < info.stateSkins.Count; i++)
			{
				Skin skin = info.stateSkins[i];
				string text4 = string.Format("{0}_State{1}", text3, i + 1);
				Skin skin2 = new Skin(text4);
				foreach (BoneData boneData in skin.Bones)
				{
					skin2.Bones.Add(boneData);
				}
				foreach (ConstraintData constraintData in skin.Constraints)
				{
					skin2.Constraints.Add(constraintData);
				}
				foreach (Skin.SkinEntry skinEntry in skin.Attachments)
				{
					Attachment attachment = skinEntry.Attachment.Copy();
					IHasTextureRegion hasTextureRegion = attachment as IHasTextureRegion;
					if (hasTextureRegion != null)
					{
						AtlasRegion atlasRegion = hasTextureRegion.Region as AtlasRegion;
						if (atlasRegion != null && atlasRegion.page == info.page)
						{
							AtlasRegion atlasRegion2 = atlasRegion.Clone();
							atlasRegion2.page = atlasPage;
							hasTextureRegion.Region = atlasRegion2;
							hasTextureRegion.UpdateRegion();
						}
					}
					skin2.SetAttachment(skinEntry.SlotIndex, skinEntry.Name, attachment);
				}
				skeletonData.Skins.Add(skin2);
				list.Add(skin2);
				StringSO stringSO = ScriptableObject.CreateInstance<StringSO>();
				stringSO.name = text4;
				stringSO.value = text4;
				list2.Add(stringSO);
			}
			EquipablePartTypeVariant equipablePartTypeVariant = info.template.typeVariants[0];
			EquipablePartTextureVariant equipablePartTextureVariant = equipablePartTypeVariant.textureVariants[0];
			EquipablePartTextureVariant equipablePartTextureVariant2 = new EquipablePartTextureVariant();
			equipablePartTextureVariant2.InitializeRuntime(equipablePartTextureVariant.name, list2, equipablePartTextureVariant.icon);
			EquipablePartTypeVariant equipablePartTypeVariant2 = new EquipablePartTypeVariant();
			equipablePartTypeVariant2.InitializeRuntime(equipablePartTypeVariant.name, new List<EquipablePartTextureVariant> { equipablePartTextureVariant2 });
			List<Color> list3 = new List<Color> { Color.white };
			list3.AddRange(info.template.colors);
			EquipablePart equipablePart = ScriptableObject.CreateInstance<EquipablePart>();
			equipablePart.name = text2;
			equipablePart.isCustom = true;
			equipablePart.InitializeRuntime(info.template.partLayer, new List<EquipablePartTypeVariant> { equipablePartTypeVariant2 }, info.template.targetSlots, list3, info.template.isBreakable, (this._customIcon != null) ? this._customIcon : info.template.icon, 0);
			this._customEquipables.Add(equipablePart);
			log.AppendLine("LOADED " + text + " -> " + text2);
			flag2 = true;
		}
		catch (Exception ex3)
		{
			foreach (Skin skin3 in list)
			{
				skeletonData.Skins.Remove(skin3);
			}
			if (material != null)
			{
				Object.Destroy(material);
			}
			Object.Destroy(texture2D);
			log.AppendLine(string.Format("SKIP {0}: failed to build custom piece: {1}", text, ex3));
			flag2 = false;
		}
		return flag2;
	}

	// Token: 0x06000269 RID: 617 RVA: 0x0000D8D8 File Offset: 0x0000BAD8
	private static bool IsPng(string path)
	{
		return string.Equals(Path.GetExtension(path), ".png", StringComparison.OrdinalIgnoreCase);
	}

	// Token: 0x0600026A RID: 618 RVA: 0x0000D8EC File Offset: 0x0000BAEC
	private static string BuildInternalName(CustomEquipableManager.TemplateInfo info, string fileName)
	{
		return string.Concat(new string[]
		{
			"Custom_",
			CustomEquipableManager.SanitizeForName(info.tabName, true),
			"_",
			CustomEquipableManager.SanitizeForName(info.templateName, true),
			"_",
			CustomEquipableManager.SanitizeForName(fileName, false)
		});
	}

	// Token: 0x0600026B RID: 619 RVA: 0x0000D944 File Offset: 0x0000BB44
	private static string GetTabFolderName(EquipablePart template)
	{
		if (template == null || template.partLayer == null)
		{
			return null;
		}
		return CustomEquipableManager.SanitizeForName(template.partLayer.value, true);
	}

	// Token: 0x0600026C RID: 620 RVA: 0x0000D970 File Offset: 0x0000BB70
	private static string GetTemplateFolderName(EquipablePart template)
	{
		if (template == null)
		{
			return null;
		}
		string text = template.name;
		string text2 = ((template.partLayer != null) ? template.partLayer.name : null);
		if (!string.IsNullOrEmpty(text2) && text2.StartsWith("PartLayer_", StringComparison.Ordinal))
		{
			string text3 = text2.Substring("PartLayer_".Length);
			string text4 = "EquipablePart_" + text3 + "_";
			if (text.StartsWith(text4, StringComparison.Ordinal))
			{
				text = text.Substring(text4.Length);
			}
		}
		return CustomEquipableManager.SanitizeForName(text.TrimStart('¤'), true);
	}

	// Token: 0x0600026D RID: 621 RVA: 0x0000DA0C File Offset: 0x0000BC0C
	private static string SanitizeForName(string value, bool replaceSpaces = true)
	{
		if (string.IsNullOrEmpty(value))
		{
			return "Unnamed";
		}
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		StringBuilder stringBuilder = new StringBuilder(value.Length);
		foreach (char c in value)
		{
			if (c == '¤' || (replaceSpaces && c == ' ') || Array.IndexOf<char>(invalidFileNameChars, c) >= 0)
			{
				stringBuilder.Append('_');
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	// Token: 0x0600026E RID: 622 RVA: 0x0000DA8C File Offset: 0x0000BC8C
	private static void WriteLog(string root, StringBuilder log)
	{
		try
		{
			Directory.CreateDirectory(root);
			File.WriteAllText(Path.Combine(root, "CustomPieces.log"), log.ToString(), Encoding.UTF8);
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[CustomEquipable] Could not write log: " + ex.Message);
		}
	}

	// Token: 0x04000227 RID: 551
	[SerializeField]
	private SkeletonDataAsset _mainCharacterSkeletonData;

	// Token: 0x04000228 RID: 552
	[SerializeField]
	private List<EquipablePart> _templates = new List<EquipablePart>();

	// Token: 0x04000229 RID: 553
	[SerializeField]
	private ListSO<Equipable> _customEquipables;

	// Token: 0x0400022A RID: 554
	[SerializeField]
	private Sprite _customIcon;

	// Token: 0x0400022B RID: 555
	private const string CustomPiecesFolderName = "CustomPieces";

	// Token: 0x0400022C RID: 556
	private const string ModdingFolderName = "Modding";

	// Token: 0x0400022D RID: 557
	private const string TemplatesFolderName = "Templates";

	// Token: 0x0400022E RID: 558
	private const string TemplateFileName = "template.png";

	// Token: 0x0400022F RID: 559
	private const string LogFileName = "CustomPieces.log";

	// Token: 0x04000230 RID: 560
	private const string CustomPieceNamePrefix = "Custom_";

	// Token: 0x04000231 RID: 561
	private const string CustomSkinNamePrefix = "CustomPiece_";

	// Token: 0x04000232 RID: 562
	private static bool s_hasAlreadyRun;

	// Token: 0x020001DC RID: 476
	private class TemplateInfo
	{
		// Token: 0x04000A0A RID: 2570
		public EquipablePart template;

		// Token: 0x04000A0B RID: 2571
		public string tabName;

		// Token: 0x04000A0C RID: 2572
		public string templateName;

		// Token: 0x04000A0D RID: 2573
		public List<Skin> stateSkins;

		// Token: 0x04000A0E RID: 2574
		public AtlasPage page;

		// Token: 0x04000A0F RID: 2575
		public Material material;

		// Token: 0x04000A10 RID: 2576
		public int width;

		// Token: 0x04000A11 RID: 2577
		public int height;
	}
}
