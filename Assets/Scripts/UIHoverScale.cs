using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

/// <summary>
/// Збільшує та підсвічує UI елемент при наведенні миші. Вішай на об'єкт з RectTransform і Graphic (Image, RawImage тощо).
/// Можна додати TextMeshProUGUI — він теж підсвітиться при наведенні.
/// </summary>
public class UIHoverScale : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Масштаб")]
    [SerializeField] [Range(1f, 1.5f)] private float hoverScale = 1.08f;
    [SerializeField] private float duration = 0.15f;

    [Header("Підсвітка")]
    [SerializeField] private bool useHighlight = true;
    [Tooltip("Колір елемента при наведенні миші. Обирай в інспекторі.")]
    [SerializeField] private Color highlightColor = Color.white;
    [Tooltip("Опціонально: перетягни сюди TextMeshPro — він теж буде підсвічуватись при наведенні.")]
    [SerializeField] private TextMeshProUGUI textToHighlight;

    [Header("Звук при наведенні")]
    [Tooltip("Відтворюється при наведенні миші на елемент. Якщо пусто — звук не грає.")]
    [SerializeField] private AudioClip hoverSound;
    [SerializeField] [Range(0f, 1f)] private float hoverSoundVolume = 1f;

    private RectTransform _rect;
    private Graphic _graphic;
    private Vector3 _normalScale;
    private Color _baseColor;
    private Color _textBaseColor;
    private float _t;

    private void Awake()
    {
        _rect = GetComponent<RectTransform>();
        _graphic = GetComponent<Graphic>();
        if (_rect != null)
            _normalScale = _rect.localScale;
        if (_graphic != null)
            _baseColor = _graphic.color;
        if (textToHighlight != null)
            _textBaseColor = textToHighlight.color;
    }

    private void OnEnable()
    {
        _t = 0f;
        if (_rect != null)
            _rect.localScale = _normalScale;
        if (_graphic != null)
            _graphic.color = _baseColor;
        if (textToHighlight != null)
            textToHighlight.color = _textBaseColor;
    }

    private void Update()
    {
        float dt = Time.unscaledDeltaTime / Mathf.Max(0.001f, duration);

        if (_rect != null)
        {
            float targetScale = _t > 0 ? hoverScale : 1f;
            float current = _rect.localScale.x / _normalScale.x;
            float newScale = Mathf.Lerp(current, targetScale, dt);
            _rect.localScale = _normalScale * newScale;
        }

        if (useHighlight)
        {
            Color targetColor = _t > 0 ? highlightColor : _baseColor;
            if (_graphic != null)
                _graphic.color = Color.Lerp(_graphic.color, targetColor, dt);
            if (textToHighlight != null)
            {
                Color textTarget = _t > 0 ? highlightColor : _textBaseColor;
                textToHighlight.color = Color.Lerp(textToHighlight.color, textTarget, dt);
            }
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _t = 1f;
        if (hoverSound != null)
            AudioSource.PlayClipAtPoint(hoverSound, Camera.main != null ? Camera.main.transform.position : Vector3.zero, hoverSoundVolume);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _t = 0f;
    }
}
