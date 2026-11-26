using System;
using UnityEngine;

// Token: 0x0200001C RID: 28
public static class BC7Page
{
	// Token: 0x060000A4 RID: 164 RVA: 0x00004D3A File Offset: 0x00002F3A
	public static int PayloadSize(int width, int height)
	{
		return (width + 3) / 4 * ((height + 3) / 4) * 16;
	}

	// Token: 0x060000A5 RID: 165 RVA: 0x00004D4A File Offset: 0x00002F4A
	public static int RoundTo4(int value)
	{
		return (value + 3) & -4;
	}

	// Token: 0x060000A6 RID: 166 RVA: 0x00004D54 File Offset: 0x00002F54
	public static bool TryReadHeader(byte[] data, out int width, out int height)
	{
		width = 0;
		height = 0;
		if (data == null || data.Length < 8)
		{
			return false;
		}
		width = BitConverter.ToInt32(data, 0);
		height = BitConverter.ToInt32(data, 4);
		return width > 0 && height > 0 && width % 4 == 0 && height % 4 == 0 && data.Length == 8 + BC7Page.PayloadSize(width, height);
	}

	// Token: 0x060000A7 RID: 167 RVA: 0x00004DAC File Offset: 0x00002FAC
	public static Texture2D CreateTexture(byte[] data, out int width, out int height)
	{
		width = 0;
		height = 0;
		Texture2D texture2D;
		string text;
		if (!BC7Page.TryCreateTexture(data, out texture2D, out text))
		{
			return null;
		}
		BC7Page.TryReadHeader(data, out width, out height);
		return texture2D;
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x00004DD8 File Offset: 0x00002FD8
	public static bool TryCreateTexture(byte[] data, out Texture2D texture, out string error)
	{
		texture = null;
		error = null;
		int num;
		int num2;
		if (!BC7Page.TryReadHeader(data, out num, out num2))
		{
			error = ((data == null || data.Length < 8) ? string.Format("shorter than the {0}-byte header", 8) : "malformed header or payload length");
			return false;
		}
		if (!SystemInfo.SupportsTextureFormat(TextureFormat.BC7))
		{
			error = "this platform does not support BC7 textures";
			return false;
		}
		int num3 = BC7Page.PayloadSize(num, num2);
		byte[] array = new byte[num3];
		Buffer.BlockCopy(data, 8, array, 0, num3);
		Texture2D texture2D = new Texture2D(num, num2, TextureFormat.BC7, false, false);
		texture2D.LoadRawTextureData(array);
		texture2D.Apply(false, true);
		texture = texture2D;
		return true;
	}

	// Token: 0x040000CC RID: 204
	public const string Extension = ".bc7";

	// Token: 0x040000CD RID: 205
	public const int HeaderSize = 8;
}
