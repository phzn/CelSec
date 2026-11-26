using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000082 RID: 130
[CreateAssetMenu(fileName = "GenesSO", menuName = "Breeding/GenesSO", order = 0)]
public class GenesSO : ScriptableObject
{
	// Token: 0x14000014 RID: 20
	// (add) Token: 0x060003CC RID: 972 RVA: 0x000130BC File Offset: 0x000112BC
	// (remove) Token: 0x060003CD RID: 973 RVA: 0x000130F4 File Offset: 0x000112F4
	public event Action<float> OnChangedHeight;

	// Token: 0x17000096 RID: 150
	// (get) Token: 0x060003CE RID: 974 RVA: 0x00013129 File Offset: 0x00011329
	// (set) Token: 0x060003CF RID: 975 RVA: 0x00013131 File Offset: 0x00011331
	public float height
	{
		get
		{
			return this._height;
		}
		set
		{
			if (this._height != value)
			{
				this._height = value;
				Action<float> onChangedHeight = this.OnChangedHeight;
				if (onChangedHeight == null)
				{
					return;
				}
				onChangedHeight(this._height);
			}
		}
	}

	// Token: 0x060003D0 RID: 976 RVA: 0x00013159 File Offset: 0x00011359
	private void TryInvokeOnChangedHeight()
	{
		Action<float> onChangedHeight = this.OnChangedHeight;
		if (onChangedHeight == null)
		{
			return;
		}
		onChangedHeight(this._height);
	}

	// Token: 0x14000015 RID: 21
	// (add) Token: 0x060003D1 RID: 977 RVA: 0x00013174 File Offset: 0x00011374
	// (remove) Token: 0x060003D2 RID: 978 RVA: 0x000131AC File Offset: 0x000113AC
	public event Action<float> OnChangedBreastSize;

	// Token: 0x17000097 RID: 151
	// (get) Token: 0x060003D3 RID: 979 RVA: 0x000131E1 File Offset: 0x000113E1
	// (set) Token: 0x060003D4 RID: 980 RVA: 0x000131E9 File Offset: 0x000113E9
	public float breastSize
	{
		get
		{
			return this._breastSize;
		}
		set
		{
			if (this._breastSize != value)
			{
				this._breastSize = value;
				Action<float> onChangedBreastSize = this.OnChangedBreastSize;
				if (onChangedBreastSize == null)
				{
					return;
				}
				onChangedBreastSize(this._breastSize);
			}
		}
	}

	// Token: 0x060003D5 RID: 981 RVA: 0x00013211 File Offset: 0x00011411
	private void TryInvokeOnChangedBreastSize()
	{
		Action<float> onChangedBreastSize = this.OnChangedBreastSize;
		if (onChangedBreastSize == null)
		{
			return;
		}
		onChangedBreastSize(this._breastSize);
	}

	// Token: 0x14000016 RID: 22
	// (add) Token: 0x060003D6 RID: 982 RVA: 0x0001322C File Offset: 0x0001142C
	// (remove) Token: 0x060003D7 RID: 983 RVA: 0x00013264 File Offset: 0x00011464
	public event Action<float> OnChangedHeadSize;

	// Token: 0x17000098 RID: 152
	// (get) Token: 0x060003D8 RID: 984 RVA: 0x00013299 File Offset: 0x00011499
	// (set) Token: 0x060003D9 RID: 985 RVA: 0x000132A1 File Offset: 0x000114A1
	public float headSize
	{
		get
		{
			return this._headSize;
		}
		set
		{
			if (this._headSize != value)
			{
				this._headSize = value;
				Action<float> onChangedHeadSize = this.OnChangedHeadSize;
				if (onChangedHeadSize == null)
				{
					return;
				}
				onChangedHeadSize(this._headSize);
			}
		}
	}

	// Token: 0x060003DA RID: 986 RVA: 0x000132C9 File Offset: 0x000114C9
	private void TryInvokeOnChangedHeadSize()
	{
		Action<float> onChangedHeadSize = this.OnChangedHeadSize;
		if (onChangedHeadSize == null)
		{
			return;
		}
		onChangedHeadSize(this._headSize);
	}

	// Token: 0x14000017 RID: 23
	// (add) Token: 0x060003DB RID: 987 RVA: 0x000132E4 File Offset: 0x000114E4
	// (remove) Token: 0x060003DC RID: 988 RVA: 0x0001331C File Offset: 0x0001151C
	public event Action<float> OnChangedHeadShape;

	// Token: 0x17000099 RID: 153
	// (get) Token: 0x060003DD RID: 989 RVA: 0x00013351 File Offset: 0x00011551
	// (set) Token: 0x060003DE RID: 990 RVA: 0x00013359 File Offset: 0x00011559
	public float headShape
	{
		get
		{
			return this._headShape;
		}
		set
		{
			if (this._headShape != value)
			{
				this._headShape = value;
				Action<float> onChangedHeadShape = this.OnChangedHeadShape;
				if (onChangedHeadShape == null)
				{
					return;
				}
				onChangedHeadShape(this._headShape);
			}
		}
	}

	// Token: 0x060003DF RID: 991 RVA: 0x00013381 File Offset: 0x00011581
	private void TryInvokeOnChangedHeadShape()
	{
		Action<float> onChangedHeadShape = this.OnChangedHeadShape;
		if (onChangedHeadShape == null)
		{
			return;
		}
		onChangedHeadShape(this._headShape);
	}

	// Token: 0x14000018 RID: 24
	// (add) Token: 0x060003E0 RID: 992 RVA: 0x0001339C File Offset: 0x0001159C
	// (remove) Token: 0x060003E1 RID: 993 RVA: 0x000133D4 File Offset: 0x000115D4
	public event Action<float> OnChangedTorsoSize;

	// Token: 0x1700009A RID: 154
	// (get) Token: 0x060003E2 RID: 994 RVA: 0x00013409 File Offset: 0x00011609
	// (set) Token: 0x060003E3 RID: 995 RVA: 0x00013411 File Offset: 0x00011611
	public float torsoSize
	{
		get
		{
			return this._torsoSize;
		}
		set
		{
			if (this._torsoSize != value)
			{
				this._torsoSize = value;
				Action<float> onChangedTorsoSize = this.OnChangedTorsoSize;
				if (onChangedTorsoSize == null)
				{
					return;
				}
				onChangedTorsoSize(this._torsoSize);
			}
		}
	}

	// Token: 0x060003E4 RID: 996 RVA: 0x00013439 File Offset: 0x00011639
	private void TryInvokeOnChangedTorsoSize()
	{
		Action<float> onChangedTorsoSize = this.OnChangedTorsoSize;
		if (onChangedTorsoSize == null)
		{
			return;
		}
		onChangedTorsoSize(this._torsoSize);
	}

	// Token: 0x14000019 RID: 25
	// (add) Token: 0x060003E5 RID: 997 RVA: 0x00013454 File Offset: 0x00011654
	// (remove) Token: 0x060003E6 RID: 998 RVA: 0x0001348C File Offset: 0x0001168C
	public event Action<float> OnChangedArmSize;

	// Token: 0x1700009B RID: 155
	// (get) Token: 0x060003E7 RID: 999 RVA: 0x000134C1 File Offset: 0x000116C1
	// (set) Token: 0x060003E8 RID: 1000 RVA: 0x000134C9 File Offset: 0x000116C9
	public float armSize
	{
		get
		{
			return this._armSize;
		}
		set
		{
			if (this._armSize != value)
			{
				this._armSize = value;
				Action<float> onChangedArmSize = this.OnChangedArmSize;
				if (onChangedArmSize == null)
				{
					return;
				}
				onChangedArmSize(this._armSize);
			}
		}
	}

	// Token: 0x060003E9 RID: 1001 RVA: 0x000134F1 File Offset: 0x000116F1
	private void TryInvokeOnChangedArmSize()
	{
		Action<float> onChangedArmSize = this.OnChangedArmSize;
		if (onChangedArmSize == null)
		{
			return;
		}
		onChangedArmSize(this._armSize);
	}

	// Token: 0x1400001A RID: 26
	// (add) Token: 0x060003EA RID: 1002 RVA: 0x0001350C File Offset: 0x0001170C
	// (remove) Token: 0x060003EB RID: 1003 RVA: 0x00013544 File Offset: 0x00011744
	public event Action<float> OnChangedHandSize;

	// Token: 0x1700009C RID: 156
	// (get) Token: 0x060003EC RID: 1004 RVA: 0x00013579 File Offset: 0x00011779
	// (set) Token: 0x060003ED RID: 1005 RVA: 0x00013581 File Offset: 0x00011781
	public float handSize
	{
		get
		{
			return this._handSize;
		}
		set
		{
			if (this._handSize != value)
			{
				this._handSize = value;
				Action<float> onChangedHandSize = this.OnChangedHandSize;
				if (onChangedHandSize == null)
				{
					return;
				}
				onChangedHandSize(this._handSize);
			}
		}
	}

	// Token: 0x060003EE RID: 1006 RVA: 0x000135A9 File Offset: 0x000117A9
	private void TryInvokeOnChangedHandSize()
	{
		Action<float> onChangedHandSize = this.OnChangedHandSize;
		if (onChangedHandSize == null)
		{
			return;
		}
		onChangedHandSize(this._handSize);
	}

	// Token: 0x1400001B RID: 27
	// (add) Token: 0x060003EF RID: 1007 RVA: 0x000135C4 File Offset: 0x000117C4
	// (remove) Token: 0x060003F0 RID: 1008 RVA: 0x000135FC File Offset: 0x000117FC
	public event Action<float> OnChangedNippleSize;

	// Token: 0x1700009D RID: 157
	// (get) Token: 0x060003F1 RID: 1009 RVA: 0x00013631 File Offset: 0x00011831
	// (set) Token: 0x060003F2 RID: 1010 RVA: 0x00013639 File Offset: 0x00011839
	public float nippleSize
	{
		get
		{
			return this._nippleSize;
		}
		set
		{
			if (this._nippleSize != value)
			{
				this._nippleSize = value;
				Action<float> onChangedNippleSize = this.OnChangedNippleSize;
				if (onChangedNippleSize == null)
				{
					return;
				}
				onChangedNippleSize(this._nippleSize);
			}
		}
	}

	// Token: 0x060003F3 RID: 1011 RVA: 0x00013661 File Offset: 0x00011861
	private void TryInvokeOnChangedNippleSize()
	{
		Action<float> onChangedNippleSize = this.OnChangedNippleSize;
		if (onChangedNippleSize == null)
		{
			return;
		}
		onChangedNippleSize(this._nippleSize);
	}

	// Token: 0x1400001C RID: 28
	// (add) Token: 0x060003F4 RID: 1012 RVA: 0x0001367C File Offset: 0x0001187C
	// (remove) Token: 0x060003F5 RID: 1013 RVA: 0x000136B4 File Offset: 0x000118B4
	public event Action<float> OnChangedThighSize;

	// Token: 0x1700009E RID: 158
	// (get) Token: 0x060003F6 RID: 1014 RVA: 0x000136E9 File Offset: 0x000118E9
	// (set) Token: 0x060003F7 RID: 1015 RVA: 0x000136F1 File Offset: 0x000118F1
	public float thighSize
	{
		get
		{
			return this._thighSize;
		}
		set
		{
			if (this._thighSize != value)
			{
				this._thighSize = value;
				Action<float> onChangedThighSize = this.OnChangedThighSize;
				if (onChangedThighSize == null)
				{
					return;
				}
				onChangedThighSize(this._thighSize);
			}
		}
	}

	// Token: 0x060003F8 RID: 1016 RVA: 0x00013719 File Offset: 0x00011919
	private void TryInvokeOnChangedThighSize()
	{
		Action<float> onChangedThighSize = this.OnChangedThighSize;
		if (onChangedThighSize == null)
		{
			return;
		}
		onChangedThighSize(this._thighSize);
	}

	// Token: 0x1400001D RID: 29
	// (add) Token: 0x060003F9 RID: 1017 RVA: 0x00013734 File Offset: 0x00011934
	// (remove) Token: 0x060003FA RID: 1018 RVA: 0x0001376C File Offset: 0x0001196C
	public event Action<float> OnChangedFootSize;

	// Token: 0x1700009F RID: 159
	// (get) Token: 0x060003FB RID: 1019 RVA: 0x000137A1 File Offset: 0x000119A1
	// (set) Token: 0x060003FC RID: 1020 RVA: 0x000137A9 File Offset: 0x000119A9
	public float footSize
	{
		get
		{
			return this._footSize;
		}
		set
		{
			if (this._footSize != value)
			{
				this._footSize = value;
				Action<float> onChangedFootSize = this.OnChangedFootSize;
				if (onChangedFootSize == null)
				{
					return;
				}
				onChangedFootSize(this._footSize);
			}
		}
	}

	// Token: 0x060003FD RID: 1021 RVA: 0x000137D1 File Offset: 0x000119D1
	private void TryInvokeOnChangedFootSize()
	{
		Action<float> onChangedFootSize = this.OnChangedFootSize;
		if (onChangedFootSize == null)
		{
			return;
		}
		onChangedFootSize(this._footSize);
	}

	// Token: 0x1400001E RID: 30
	// (add) Token: 0x060003FE RID: 1022 RVA: 0x000137EC File Offset: 0x000119EC
	// (remove) Token: 0x060003FF RID: 1023 RVA: 0x00013824 File Offset: 0x00011A24
	public event Action<float> OnChangedWaistSize;

	// Token: 0x170000A0 RID: 160
	// (get) Token: 0x06000400 RID: 1024 RVA: 0x00013859 File Offset: 0x00011A59
	// (set) Token: 0x06000401 RID: 1025 RVA: 0x00013861 File Offset: 0x00011A61
	public float waistSize
	{
		get
		{
			return this._waistSize;
		}
		set
		{
			if (this._waistSize != value)
			{
				this._waistSize = value;
				Action<float> onChangedWaistSize = this.OnChangedWaistSize;
				if (onChangedWaistSize == null)
				{
					return;
				}
				onChangedWaistSize(this._waistSize);
			}
		}
	}

	// Token: 0x06000402 RID: 1026 RVA: 0x00013889 File Offset: 0x00011A89
	private void TryInvokeOnChangedWaistSize()
	{
		Action<float> onChangedWaistSize = this.OnChangedWaistSize;
		if (onChangedWaistSize == null)
		{
			return;
		}
		onChangedWaistSize(this._waistSize);
	}

	// Token: 0x1400001F RID: 31
	// (add) Token: 0x06000403 RID: 1027 RVA: 0x000138A4 File Offset: 0x00011AA4
	// (remove) Token: 0x06000404 RID: 1028 RVA: 0x000138DC File Offset: 0x00011ADC
	public event Action<Color> OnChangedSkinColor;

	// Token: 0x170000A1 RID: 161
	// (get) Token: 0x06000405 RID: 1029 RVA: 0x00013911 File Offset: 0x00011B11
	// (set) Token: 0x06000406 RID: 1030 RVA: 0x00013919 File Offset: 0x00011B19
	public Color skinColor
	{
		get
		{
			return this._skinColor;
		}
		set
		{
			if (this._skinColor != value)
			{
				this._skinColor = value;
				Action<Color> onChangedSkinColor = this.OnChangedSkinColor;
				if (onChangedSkinColor == null)
				{
					return;
				}
				onChangedSkinColor(this._skinColor);
			}
		}
	}

	// Token: 0x06000407 RID: 1031 RVA: 0x00013946 File Offset: 0x00011B46
	private void TryInvokeOnChangedSkinColor()
	{
		Action<Color> onChangedSkinColor = this.OnChangedSkinColor;
		if (onChangedSkinColor == null)
		{
			return;
		}
		onChangedSkinColor(this._skinColor);
	}

	// Token: 0x14000020 RID: 32
	// (add) Token: 0x06000408 RID: 1032 RVA: 0x00013960 File Offset: 0x00011B60
	// (remove) Token: 0x06000409 RID: 1033 RVA: 0x00013998 File Offset: 0x00011B98
	public event Action<Color> OnChangedHairColor;

	// Token: 0x170000A2 RID: 162
	// (get) Token: 0x0600040A RID: 1034 RVA: 0x000139CD File Offset: 0x00011BCD
	// (set) Token: 0x0600040B RID: 1035 RVA: 0x000139D5 File Offset: 0x00011BD5
	public Color hairColor
	{
		get
		{
			return this._hairColor;
		}
		set
		{
			if (this._hairColor != value)
			{
				this._hairColor = value;
				Action<Color> onChangedHairColor = this.OnChangedHairColor;
				if (onChangedHairColor == null)
				{
					return;
				}
				onChangedHairColor(this._hairColor);
			}
		}
	}

	// Token: 0x0600040C RID: 1036 RVA: 0x00013A02 File Offset: 0x00011C02
	private void TryInvokeOnChangedHairColor()
	{
		Action<Color> onChangedHairColor = this.OnChangedHairColor;
		if (onChangedHairColor == null)
		{
			return;
		}
		onChangedHairColor(this._hairColor);
	}

	// Token: 0x14000021 RID: 33
	// (add) Token: 0x0600040D RID: 1037 RVA: 0x00013A1C File Offset: 0x00011C1C
	// (remove) Token: 0x0600040E RID: 1038 RVA: 0x00013A54 File Offset: 0x00011C54
	public event Action<Color> OnChangedHairGradientColor;

	// Token: 0x170000A3 RID: 163
	// (get) Token: 0x0600040F RID: 1039 RVA: 0x00013A89 File Offset: 0x00011C89
	// (set) Token: 0x06000410 RID: 1040 RVA: 0x00013A91 File Offset: 0x00011C91
	public Color hairGradientColor
	{
		get
		{
			return this._hairGradientColor;
		}
		set
		{
			if (this._hairGradientColor != value)
			{
				this._hairGradientColor = value;
				Action<Color> onChangedHairGradientColor = this.OnChangedHairGradientColor;
				if (onChangedHairGradientColor == null)
				{
					return;
				}
				onChangedHairGradientColor(this._hairGradientColor);
			}
		}
	}

	// Token: 0x06000411 RID: 1041 RVA: 0x00013ABE File Offset: 0x00011CBE
	private void TryInvokeOnChangedHairGradientColor()
	{
		Action<Color> onChangedHairGradientColor = this.OnChangedHairGradientColor;
		if (onChangedHairGradientColor == null)
		{
			return;
		}
		onChangedHairGradientColor(this._hairGradientColor);
	}

	// Token: 0x14000022 RID: 34
	// (add) Token: 0x06000412 RID: 1042 RVA: 0x00013AD8 File Offset: 0x00011CD8
	// (remove) Token: 0x06000413 RID: 1043 RVA: 0x00013B10 File Offset: 0x00011D10
	public event Action<PawnEyeColorSO> OnChangedEyeColor;

	// Token: 0x170000A4 RID: 164
	// (get) Token: 0x06000414 RID: 1044 RVA: 0x00013B45 File Offset: 0x00011D45
	// (set) Token: 0x06000415 RID: 1045 RVA: 0x00013B4D File Offset: 0x00011D4D
	public PawnEyeColorSO eyeColor
	{
		get
		{
			return this._eyeColor;
		}
		set
		{
			if (this._eyeColor != value)
			{
				this._eyeColor = value;
				Action<PawnEyeColorSO> onChangedEyeColor = this.OnChangedEyeColor;
				if (onChangedEyeColor == null)
				{
					return;
				}
				onChangedEyeColor(this._eyeColor);
			}
		}
	}

	// Token: 0x06000416 RID: 1046 RVA: 0x00013B7A File Offset: 0x00011D7A
	private void TryInvokeOnChangedEyeColor()
	{
		Action<PawnEyeColorSO> onChangedEyeColor = this.OnChangedEyeColor;
		if (onChangedEyeColor == null)
		{
			return;
		}
		onChangedEyeColor(this._eyeColor);
	}

	// Token: 0x14000023 RID: 35
	// (add) Token: 0x06000417 RID: 1047 RVA: 0x00013B94 File Offset: 0x00011D94
	// (remove) Token: 0x06000418 RID: 1048 RVA: 0x00013BCC File Offset: 0x00011DCC
	public event Action<ColorSO> OnChangedScleraColor;

	// Token: 0x170000A5 RID: 165
	// (get) Token: 0x06000419 RID: 1049 RVA: 0x00013C01 File Offset: 0x00011E01
	// (set) Token: 0x0600041A RID: 1050 RVA: 0x00013C09 File Offset: 0x00011E09
	public ColorSO scleraColor
	{
		get
		{
			return this._scleraColor;
		}
		set
		{
			if (this._scleraColor != value)
			{
				this._scleraColor = value;
				Action<ColorSO> onChangedScleraColor = this.OnChangedScleraColor;
				if (onChangedScleraColor == null)
				{
					return;
				}
				onChangedScleraColor(this._scleraColor);
			}
		}
	}

	// Token: 0x0600041B RID: 1051 RVA: 0x00013C36 File Offset: 0x00011E36
	private void TryInvokeOnChangedScleraColor()
	{
		Action<ColorSO> onChangedScleraColor = this.OnChangedScleraColor;
		if (onChangedScleraColor == null)
		{
			return;
		}
		onChangedScleraColor(this._scleraColor);
	}

	// Token: 0x0600041C RID: 1052 RVA: 0x00013C50 File Offset: 0x00011E50
	public void CopyFrom(GenesSO other)
	{
		this.height = other.height;
		this.breastSize = other.breastSize;
		this.headSize = other.headSize;
		this.headShape = other.headShape;
		this.torsoSize = other.torsoSize;
		this.armSize = other.armSize;
		this.handSize = other.handSize;
		this.nippleSize = other.nippleSize;
		this.thighSize = other.thighSize;
		this.footSize = other.footSize;
		this.waistSize = other.waistSize;
		this.skinColor = other.skinColor;
		this.hairColor = other.hairColor;
		this.hairGradientColor = other.hairGradientColor;
		this.eyeColor = other.eyeColor;
		this.scleraColor = other.scleraColor;
	}

	// Token: 0x04000352 RID: 850
	[SerializeField]
	private float _height;

	// Token: 0x04000354 RID: 852
	[SerializeField]
	private float _breastSize;

	// Token: 0x04000356 RID: 854
	[SerializeField]
	private float _headSize;

	// Token: 0x04000358 RID: 856
	[SerializeField]
	private float _headShape;

	// Token: 0x0400035A RID: 858
	[SerializeField]
	private float _torsoSize;

	// Token: 0x0400035C RID: 860
	[SerializeField]
	private float _armSize;

	// Token: 0x0400035E RID: 862
	[SerializeField]
	private float _handSize;

	// Token: 0x04000360 RID: 864
	[SerializeField]
	private float _nippleSize;

	// Token: 0x04000362 RID: 866
	[SerializeField]
	private float _thighSize;

	// Token: 0x04000364 RID: 868
	[SerializeField]
	private float _footSize;

	// Token: 0x04000366 RID: 870
	[SerializeField]
	private float _waistSize;

	// Token: 0x04000368 RID: 872
	[SerializeField]
	private Color _skinColor;

	// Token: 0x0400036A RID: 874
	[SerializeField]
	private Color _hairColor;

	// Token: 0x0400036C RID: 876
	[SerializeField]
	private Color _hairGradientColor;

	// Token: 0x0400036E RID: 878
	[SerializeField]
	private PawnEyeColorSO _eyeColor;

	// Token: 0x04000370 RID: 880
	[SerializeField]
	private ColorSO _scleraColor;
}
