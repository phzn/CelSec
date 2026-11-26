using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x020000AD RID: 173
public class Menu_CharacterCustomization_ColorPicker : MonoBehaviour
{
	// Token: 0x14000026 RID: 38
	// (add) Token: 0x0600050D RID: 1293 RVA: 0x00017984 File Offset: 0x00015B84
	// (remove) Token: 0x0600050E RID: 1294 RVA: 0x000179BC File Offset: 0x00015BBC
	public event Action<Color> OnColorChanged;

	// Token: 0x170000CB RID: 203
	// (get) Token: 0x0600050F RID: 1295 RVA: 0x000179F1 File Offset: 0x00015BF1
	// (set) Token: 0x06000510 RID: 1296 RVA: 0x000179F9 File Offset: 0x00015BF9
	public Color currentColor { get; private set; } = Color.white;

	// Token: 0x06000511 RID: 1297 RVA: 0x00017A04 File Offset: 0x00015C04
	private void Awake()
	{
		this._hueTexture = this.CreateGradientTexture();
		this._saturationTexture = this.CreateGradientTexture();
		this._valueTexture = this.CreateGradientTexture();
		if (this._hueBar != null)
		{
			this._hueBar.texture = this._hueTexture;
		}
		if (this._saturationBar != null)
		{
			this._saturationBar.texture = this._saturationTexture;
		}
		if (this._valueBar != null)
		{
			this._valueBar.texture = this._valueTexture;
		}
		this.RefreshHueGradient();
		float num;
		float num2;
		float num3;
		Color.RGBToHSV(this.currentColor, out num, out num2, out num3);
		this.RefreshSaturationGradient(num, num3);
		this.RefreshValueGradient(num, num2);
		this.UpdateValueLabels(num, num2, num3);
	}

	// Token: 0x06000512 RID: 1298 RVA: 0x00017AC4 File Offset: 0x00015CC4
	private void OnDestroy()
	{
		if (this._hueTexture != null)
		{
			Object.Destroy(this._hueTexture);
		}
		if (this._saturationTexture != null)
		{
			Object.Destroy(this._saturationTexture);
		}
		if (this._valueTexture != null)
		{
			Object.Destroy(this._valueTexture);
		}
	}

	// Token: 0x06000513 RID: 1299 RVA: 0x00017B1C File Offset: 0x00015D1C
	private void OnEnable()
	{
		if (this._hueSlider != null)
		{
			this._hueSlider.onValueChanged.AddListener(new UnityAction<float>(this.OnSliderValueChanged));
		}
		if (this._saturationSlider != null)
		{
			this._saturationSlider.onValueChanged.AddListener(new UnityAction<float>(this.OnSliderValueChanged));
		}
		if (this._valueSlider != null)
		{
			this._valueSlider.onValueChanged.AddListener(new UnityAction<float>(this.OnSliderValueChanged));
		}
		this.ConfigureNavigation();
	}

	// Token: 0x06000514 RID: 1300 RVA: 0x00017BB0 File Offset: 0x00015DB0
	private void ConfigureNavigation()
	{
		Menu_CharacterCustomization_ColorPicker.SetSliderNavigation(this._hueSlider, this._navigateUpFromHue, this._saturationSlider);
		Menu_CharacterCustomization_ColorPicker.SetSliderNavigation(this._saturationSlider, this._hueSlider, this._valueSlider);
		Menu_CharacterCustomization_ColorPicker.SetSliderNavigation(this._valueSlider, this._saturationSlider, this._navigateDownFromValue);
	}

	// Token: 0x06000515 RID: 1301 RVA: 0x00017C04 File Offset: 0x00015E04
	private static void SetSliderNavigation(Slider slider, global::UnityEngine.UI.Selectable up, global::UnityEngine.UI.Selectable down)
	{
		if (slider == null)
		{
			return;
		}
		Navigation navigation = slider.navigation;
		navigation.mode = Navigation.Mode.Explicit;
		navigation.selectOnUp = up;
		navigation.selectOnDown = down;
		navigation.selectOnLeft = null;
		navigation.selectOnRight = null;
		slider.navigation = navigation;
	}

	// Token: 0x06000516 RID: 1302 RVA: 0x00017C54 File Offset: 0x00015E54
	private void OnDisable()
	{
		if (this._hueSlider != null)
		{
			this._hueSlider.onValueChanged.RemoveListener(new UnityAction<float>(this.OnSliderValueChanged));
		}
		if (this._saturationSlider != null)
		{
			this._saturationSlider.onValueChanged.RemoveListener(new UnityAction<float>(this.OnSliderValueChanged));
		}
		if (this._valueSlider != null)
		{
			this._valueSlider.onValueChanged.RemoveListener(new UnityAction<float>(this.OnSliderValueChanged));
		}
	}

	// Token: 0x06000517 RID: 1303 RVA: 0x00017CE0 File Offset: 0x00015EE0
	private void OnSliderValueChanged(float _)
	{
		if (this._isSyncing)
		{
			return;
		}
		float num = ((this._hueSlider != null) ? (this._hueSlider.value / 360f) : 0f);
		float num2 = ((this._saturationSlider != null) ? (this._saturationSlider.value / 100f) : 0f);
		float num3 = ((this._valueSlider != null) ? (this._valueSlider.value / 100f) : 0f);
		Color color = Color.HSVToRGB(num, num2, num3);
		this.RefreshSaturationGradient(num, num3);
		this.RefreshValueGradient(num, num2);
		this.UpdateValueLabels(num, num2, num3);
		Action<Color> onColorChanged = this.OnColorChanged;
		if (onColorChanged == null)
		{
			return;
		}
		onColorChanged(color);
	}

	// Token: 0x06000518 RID: 1304 RVA: 0x00017DA0 File Offset: 0x00015FA0
	public void SetColor(Color color)
	{
		this._isSyncing = true;
		float num;
		float num2;
		float num3;
		Color.RGBToHSV(color, out num, out num2, out num3);
		if (this._hueSlider != null)
		{
			this._hueSlider.SetValueWithoutNotify(num * 360f);
		}
		if (this._saturationSlider != null)
		{
			this._saturationSlider.SetValueWithoutNotify(num2 * 100f);
		}
		if (this._valueSlider != null)
		{
			this._valueSlider.SetValueWithoutNotify(num3 * 100f);
		}
		this._isSyncing = false;
		this.RefreshSaturationGradient(num, num3);
		this.RefreshValueGradient(num, num2);
		this.UpdateValueLabels(num, num2, num3);
	}

	// Token: 0x06000519 RID: 1305 RVA: 0x00017E40 File Offset: 0x00016040
	public void SetInteractable(bool interactable)
	{
		if (this._hueSlider != null)
		{
			this._hueSlider.interactable = interactable;
		}
		if (this._saturationSlider != null)
		{
			this._saturationSlider.interactable = interactable;
		}
		if (this._valueSlider != null)
		{
			this._valueSlider.interactable = interactable;
		}
	}

	// Token: 0x0600051A RID: 1306 RVA: 0x00017E9C File Offset: 0x0001609C
	private void UpdateValueLabels(float hue, float saturation, float value)
	{
		if (this._hueValueText != null)
		{
			this._hueValueText.text = Mathf.RoundToInt(Mathf.Repeat(hue, 1f) * 360f).ToString();
		}
		if (this._saturationValueText != null)
		{
			this._saturationValueText.text = Mathf.RoundToInt(saturation * 100f).ToString();
		}
		if (this._valueValueText != null)
		{
			this._valueValueText.text = Mathf.RoundToInt(value * 100f).ToString();
		}
	}

	// Token: 0x0600051B RID: 1307 RVA: 0x00017F3A File Offset: 0x0001613A
	private Texture2D CreateGradientTexture()
	{
		return new Texture2D(128, 1, TextureFormat.RGBA32, false)
		{
			wrapMode = TextureWrapMode.Clamp,
			filterMode = FilterMode.Bilinear,
			hideFlags = HideFlags.HideAndDontSave
		};
	}

	// Token: 0x0600051C RID: 1308 RVA: 0x00017F60 File Offset: 0x00016160
	private void RefreshHueGradient()
	{
		if (this._hueTexture == null)
		{
			return;
		}
		for (int i = 0; i < 128; i++)
		{
			float num = (float)i / 127f;
			this._hueTexture.SetPixel(i, 0, Color.HSVToRGB(num, 1f, 1f));
		}
		this._hueTexture.Apply(false, false);
	}

	// Token: 0x0600051D RID: 1309 RVA: 0x00017FC0 File Offset: 0x000161C0
	private void RefreshSaturationGradient(float hue, float value)
	{
		if (this._saturationTexture == null)
		{
			return;
		}
		for (int i = 0; i < 128; i++)
		{
			float num = (float)i / 127f;
			this._saturationTexture.SetPixel(i, 0, Color.HSVToRGB(hue, num, value));
		}
		this._saturationTexture.Apply(false, false);
	}

	// Token: 0x0600051E RID: 1310 RVA: 0x00018018 File Offset: 0x00016218
	private void RefreshValueGradient(float hue, float saturation)
	{
		if (this._valueTexture == null)
		{
			return;
		}
		for (int i = 0; i < 128; i++)
		{
			float num = (float)i / 127f;
			this._valueTexture.SetPixel(i, 0, Color.HSVToRGB(hue, saturation, num));
		}
		this._valueTexture.Apply(false, false);
	}

	// Token: 0x0400042E RID: 1070
	[SerializeField]
	private Slider _hueSlider;

	// Token: 0x0400042F RID: 1071
	[SerializeField]
	private Slider _saturationSlider;

	// Token: 0x04000430 RID: 1072
	[SerializeField]
	private Slider _valueSlider;

	// Token: 0x04000431 RID: 1073
	[Header("Readouts (optional)")]
	[SerializeField]
	private TMP_Text _hueValueText;

	// Token: 0x04000432 RID: 1074
	[SerializeField]
	private TMP_Text _saturationValueText;

	// Token: 0x04000433 RID: 1075
	[SerializeField]
	private TMP_Text _valueValueText;

	// Token: 0x04000434 RID: 1076
	[Header("Gradient bars (optional)")]
	[SerializeField]
	private RawImage _hueBar;

	// Token: 0x04000435 RID: 1077
	[SerializeField]
	private RawImage _saturationBar;

	// Token: 0x04000436 RID: 1078
	[SerializeField]
	private RawImage _valueBar;

	// Token: 0x04000437 RID: 1079
	[Header("Navigation")]
	[Tooltip("Selectable focused when navigating up from the hue slider.")]
	[SerializeField]
	private global::UnityEngine.UI.Selectable _navigateUpFromHue;

	// Token: 0x04000438 RID: 1080
	[Tooltip("Selectable focused when navigating down from the value slider.")]
	[SerializeField]
	private global::UnityEngine.UI.Selectable _navigateDownFromValue;

	// Token: 0x0400043B RID: 1083
	private const int GradientWidth = 128;

	// Token: 0x0400043C RID: 1084
	private const float SaturationValueRange = 100f;

	// Token: 0x0400043D RID: 1085
	private Texture2D _hueTexture;

	// Token: 0x0400043E RID: 1086
	private Texture2D _saturationTexture;

	// Token: 0x0400043F RID: 1087
	private Texture2D _valueTexture;

	// Token: 0x04000440 RID: 1088
	private bool _isSyncing;
}
