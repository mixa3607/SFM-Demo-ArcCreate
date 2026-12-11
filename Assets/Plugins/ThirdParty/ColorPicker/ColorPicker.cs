using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static UnityEngine.Mathf;

[ExecuteInEditMode, RequireComponent(typeof(Image))]
public class ColorPicker : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    private const float Recip2Pi = 0.5f / PI;
    private const string ColorPickerShaderName = "UI/ColorPicker";

    private static readonly int _HSV = Shader.PropertyToID(nameof(_HSV));
    private static readonly int _AspectRatio = Shader.PropertyToID(nameof(_AspectRatio));
    private static readonly int _HueCircleInner = Shader.PropertyToID(nameof(_HueCircleInner));
    private static readonly int _SVSquareSize = Shader.PropertyToID(nameof(_SVSquareSize));

    [SerializeField, HideInInspector] private Shader colorPickerShader;
    private Material generatedMaterial;

    private enum PointerDownLocation { HueCircle, SVSquare, Outside }
    private PointerDownLocation pointerDownLocation = PointerDownLocation.Outside;

    private RectTransform rectTransform;
    private Image image;

    private float h, s, v;

    public Color color
    {
        get => Color.HSVToRGB(h, s, v, true);
        set
        {
            Color.RGBToHSV(value, out h, out s, out v);
            ApplyColor();
        }
    }

    public event Action<Color> onColorChanged;

    public void SetColorWithoutNotify(Color c)
    {
        Color.RGBToHSV(c, out h, out s, out v);
        if (image != null && image.material != null)
        {
            image.material.SetVector(_HSV, new Vector4(h, s, v, 0f));
        }
    }

    private void Awake()
    {
        rectTransform = transform as RectTransform;
        image = GetComponent<Image>();
        h = 0f;
        s = 0f;

        if (WrongShader())
        {
            Debug.LogWarning("Color picker requires image material with UI/ColorPicker shader.");
            if (Application.isPlaying && colorPickerShader != null)
            {
                generatedMaterial = new Material(colorPickerShader);
                generatedMaterial.hideFlags = HideFlags.HideAndDontSave;
                image.material = generatedMaterial;
            }
        }
        else
        {
            ApplyColor();
        }
    }

    private void Reset()
    {
        colorPickerShader = Shader.Find(ColorPickerShaderName);
    }

    private bool WrongShader()
    {
        return image == null || image.material == null || image.material.shader == null
            || image.material.shader.name != ColorPickerShaderName;
    }

    private void Update()
    {
        if (!WrongShader() && rectTransform != null)
        {
            var rect = rectTransform.rect;
            if (rect.height > 0f)
            {
                image.material.SetFloat(_AspectRatio, rect.width / rect.height);
            }
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (WrongShader())
            return;

        var pos = GetRelativePosition(eventData);

        if (pointerDownLocation == PointerDownLocation.HueCircle)
        {
            h = (Atan2(pos.y, pos.x) * Recip2Pi + 1f) % 1f;
            ApplyColor();
        }

        if (pointerDownLocation == PointerDownLocation.SVSquare)
        {
            var size = image.material.GetFloat(_SVSquareSize);
            s = InverseLerp(-size, size, pos.x);
            v = InverseLerp(-size, size, pos.y);
            ApplyColor();
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (WrongShader())
            return;

        var pos = GetRelativePosition(eventData);
        var r = pos.magnitude;

        if (r < 0.5f && r > image.material.GetFloat(_HueCircleInner))
        {
            pointerDownLocation = PointerDownLocation.HueCircle;
            h = (Atan2(pos.y, pos.x) * Recip2Pi + 1f) % 1f;
            ApplyColor();
            return;
        }

        var size = image.material.GetFloat(_SVSquareSize);
        if (pos.x >= -size && pos.x <= size && pos.y >= -size && pos.y <= size)
        {
            pointerDownLocation = PointerDownLocation.SVSquare;
            s = InverseLerp(-size, size, pos.x);
            v = InverseLerp(-size, size, pos.y);
            ApplyColor();
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        pointerDownLocation = PointerDownLocation.Outside;
    }

    private void ApplyColor()
    {
        if (image != null && image.material != null)
        {
            image.material.SetVector(_HSV, new Vector4(h, s, v, 0f));
        }

        onColorChanged?.Invoke(color);
    }

    private void OnDestroy()
    {
        if (generatedMaterial != null)
        {
            DestroyImmediate(generatedMaterial);
        }
    }

    public Vector2 GetRelativePosition(PointerEventData eventData)
    {
        var rect = GetSquaredRect();
        RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, eventData.position, eventData.pressEventCamera, out var rtPos);
        return new Vector2(InverseLerpUnclamped(rect.xMin, rect.xMax, rtPos.x), InverseLerpUnclamped(rect.yMin, rect.yMax, rtPos.y)) - Vector2.one * 0.5f;
    }

    public Rect GetSquaredRect()
    {
        var rect = rectTransform.rect;
        var smallestDimension = Min(rect.width, rect.height);
        return new Rect(rect.center - Vector2.one * smallestDimension * 0.5f, Vector2.one * smallestDimension);
    }

    public float InverseLerpUnclamped(float min, float max, float value)
    {
        return (value - min) / (max - min);
    }
}
