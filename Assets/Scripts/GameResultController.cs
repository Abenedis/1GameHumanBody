using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Управление результатом игры. Два слоя: нижний — первая картинка, верхний — вторая.
/// После заполнения всех 4 целей: вторая картинка проявляется поверх первой, затем первая исчезает.
/// </summary>
public class GameResultController : MonoBehaviour
{
    [Header("Два слоя RawImage (нижний = первая картинка, верхний = вторая)")]
    [Tooltip("Нижний слой — первая картинка по умолчанию")]
    public RawImage resultRawImageBack;
    [Tooltip("Верхний слой — вторая картинка, проявляется поверх первой")]
    public RawImage resultRawImageFront;

    [Tooltip("Первая картинка")]
    public Texture imageDefault;
    [Tooltip("Вторая картинка (победа)")]
    public Texture imageSuccess;

    [Header("Три UI-объекта (первый растворяется; выигрыш — второй, проигрыш — третий)")]
    [Tooltip("Исчезает вместе с первой картинкой фона")]
    public GameObject uiObjectFirst;
    [Tooltip("Появляется при выигрыше")]
    public GameObject uiObjectSecond;
    [Tooltip("Появляется при проигрыше")]
    public GameObject uiObjectThird;

    [Header("Переход")]
    [Tooltip("Задержка перед появлением фона (RawImage)")]
    [SerializeField] private float delayBeforeTransition = 1.4f;
    [Tooltip("Дополнительная задержка для Canvas (текст появляется на столько позже картинки)")]
    [SerializeField] private float canvasDelayExtra = 0.5f;
    [SerializeField] private float transitionDuration = 1f;

    private bool _transitionStarted;
    private bool _isWin;

    /// <summary>Вызывается, когда Canvas 2 (выигрыш) или Canvas 3 (проигрыш) начал показываться (после задержки, в начале появления).</summary>
    public event System.Action OnResultCanvasShowing;

    private static CanvasGroup GetOrAddCanvasGroup(GameObject go)
    {
        if (go == null) return null;
        var cg = go.GetComponent<CanvasGroup>();
        if (cg == null) cg = go.AddComponent<CanvasGroup>();
        return cg;
    }

    private void Start()
    {
        if (resultRawImageBack != null && imageDefault != null)
        {
            resultRawImageBack.texture = imageDefault;
            resultRawImageBack.color = Color.white;
        }
        if (resultRawImageFront != null && imageSuccess != null)
        {
            resultRawImageFront.texture = imageSuccess;
            Color c = resultRawImageFront.color;
            c.a = 0f;
            resultRawImageFront.color = c;
        }
        var cgFirst = GetOrAddCanvasGroup(uiObjectFirst);
        if (cgFirst != null) cgFirst.alpha = 1f;
        if (uiObjectSecond != null) uiObjectSecond.SetActive(false);
        if (uiObjectThird != null) uiObjectThird.SetActive(false);
    }

    /// <summary>Запускает переход: при выигрыше показывается второй Canvas, при проигрыше — третий. Логику выигрыша/проигрыша добавь при вызове.</summary>
    public void StartImageTransition(bool isWin = true)
    {
        if (_transitionStarted) return;
        _transitionStarted = true;
        _isWin = isWin;
        StartCoroutine(TransitionRoutine());
    }

    private IEnumerator TransitionRoutine()
    {
        if (resultRawImageBack == null || resultRawImageFront == null || imageSuccess == null) yield break;

        resultRawImageFront.texture = imageSuccess;
        resultRawImageFront.gameObject.SetActive(true);
        Color cFront = resultRawImageFront.color;
        cFront.a = 0f;
        resultRawImageFront.color = cFront;

        CanvasGroup cgFirst = GetOrAddCanvasGroup(uiObjectFirst);
        GameObject uiToShow = _isWin ? uiObjectSecond : uiObjectThird;
        if (uiObjectSecond != null) uiObjectSecond.SetActive(_isWin);
        if (uiObjectThird != null) uiObjectThird.SetActive(!_isWin);
        CanvasGroup cgToShow = GetOrAddCanvasGroup(uiToShow);
        if (cgToShow != null) cgToShow.alpha = 0f;

        yield return new WaitForSeconds(Mathf.Max(0f, delayBeforeTransition));

        OnResultCanvasShowing?.Invoke();

        // 1) Картинка проявляется сразу; Canvas — с задержкой canvasDelayExtra
        float extra = Mathf.Max(0f, canvasDelayExtra);
        float phaseDuration = transitionDuration + extra;
        for (float elapsed = 0f; elapsed < phaseDuration; elapsed += Time.deltaTime)
        {
            float rawT = elapsed / transitionDuration;
            float rawA = Mathf.Clamp01(rawT);
            cFront.a = rawA;
            resultRawImageFront.color = cFront;

            float canT = (elapsed - extra) / transitionDuration;
            float canA = Mathf.Clamp01(canT);
            if (cgToShow != null) cgToShow.alpha = canA;

            yield return null;
        }
        cFront.a = 1f;
        resultRawImageFront.color = cFront;
        if (cgToShow != null) cgToShow.alpha = 1f;

        // 2) Первая картинка и первый UI-объект растворяются
        Color cBack = resultRawImageBack.color;
        for (float t = 0; t < 1f; t += Time.deltaTime / transitionDuration)
        {
            float a = 1f - Mathf.Clamp01(t);
            cBack.a = a;
            resultRawImageBack.color = cBack;
            if (cgFirst != null) cgFirst.alpha = a;
            yield return null;
        }
        cBack.a = 0f;
        resultRawImageBack.color = cBack;
        if (cgFirst != null) cgFirst.alpha = 0f;
        if (uiObjectFirst != null) uiObjectFirst.SetActive(false);
    }
}
