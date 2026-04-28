using UnityEngine;

public class GameObjectsHolder : MonoBehaviour
{
    [Header("Чотири ігрових об'єкти (признач в інспекторі)")]
    public GameObject object1;
    public GameObject object2;
    public GameObject object3;
    public GameObject object4;

    [Header("Ще два об'єкти (признач в інспекторі, логіку додамо далі)")]
    public GameObject object5;
    public GameObject object6;

    [Header("Новий UI: кнопка (плавно з'являється через 2.5 сек)")]
    [Tooltip("Признач кнопку або будь-який UI-елемент. На ньому має бути CanvasGroup (додасться автоматично, якщо немає).")]
    public GameObject uiButtonToReveal;
    [SerializeField] private float uiRevealDelay = 2.5f;
    [SerializeField] private float uiRevealDuration = 0.6f;
    private float _uiRevealTime = -1f;
    private CanvasGroup _uiRevealCanvasGroup;

    [Header("Кінцеві точки (X, Y) для кожного об'єкта")]
    public Vector2 target1 = new Vector2(-2.71995f, 2.091111f);
    public Vector2 target2 = new Vector2(2.560049f, -0.7088881f);
    public Vector2 target3 = new Vector2(2.68005f, 2.091111f);
    public Vector2 target4 = new Vector2(-2.619951f, -0.7088881f);

    [Header("Звук при зупинці молекули (об'єкт досяг точки)")]
    [Tooltip("Відтворюється, коли кожна з молекул 1–4 зупиняється в кінцевій точці.")]
    [SerializeField] private AudioClip moleculeStopSound;
    [SerializeField] [Range(0f, 1f)] private float moleculeStopSoundVolume = 1f;

    [Header("Рух дугою (час і висота дуги)")]
    [SerializeField] private float object1Duration = 2f;
    [Tooltip("Від 0 до 1: яка частка довжини шляху йде на вигин дуги. 0.1 = невелика дуга, 0.25 = помітніша.")]
    [SerializeField] [Range(0.05f, 0.4f)] private float object1ArcHeight = 0.12f;
    [SerializeField] private float object2Duration = 1.5f;
    [SerializeField] [Range(0.05f, 0.4f)] private float object2ArcHeight = 0.12f;
    [SerializeField] private float object3Duration = 2f;
    [SerializeField] [Range(0.05f, 0.4f)] private float object3ArcHeight = 0.12f;
    [SerializeField] private float object4Duration = 2f;
    [SerializeField] [Range(0.05f, 0.4f)] private float object4ArcHeight = 0.12f;

    private bool _movementStarted;
    private float _object1Time;
    private Vector2 _object1Start;
    private float _object1StartZ;
    private float _object2Time;
    private Vector2 _object2Start;
    private float _object2StartZ;
    private float _object3Time;
    private Vector2 _object3Start;
    private float _object3StartZ;
    private float _object4Time;
    private Vector2 _object4Start;
    private float _object4StartZ;
    private bool _sound1Played;
    private bool _sound2Played;
    private bool _sound3Played;
    private bool _sound4Played;

    private float _elapsedTime;
    private Vector3 _object1OriginalScale;
    private Vector3 _object2OriginalScale;
    private Vector3 _object3OriginalScale;
    private Vector3 _object4OriginalScale;

    [Header("Пульс масштабу старих об'єктів (трохи збільшити і назад)")]
    [SerializeField] private float pulseScaleMultiplier = 6.4f;
    [SerializeField] private float pulseDuration = 0.7f;
    [Tooltip("Затримка для ПЕРШОГО та ТРЕТЬОГО старих об'єктів (1 і 3)")]
    [SerializeField] private float pulse13Delay = 2.3f;
    [Tooltip("Затримка для ДРУГОГО та ЧЕТВЕРТОГО старих об'єктів (2 і 4)")]
    [SerializeField] private float pulse24Delay = 1.8f;
    private float _pulse13Time = -1f;
    private float _pulse24Time = -1f;
    private UIHoverScale _hover1;
    private UIHoverScale _hover2;
    private UIHoverScale _hover3;
    private UIHoverScale _hover4;

    [Header("Новий перший об'єкт (object5) — скейл по Y")]
    [SerializeField] private float object5ScaleDuration = 2f;
    private const float Object5ScaleYEnd = 1.250896f;
    private float _object5ScaleTime = -1f;
    private float _object5ScaleX;
    private float _object5ScaleZ;

    [Header("Новий другий об'єкт (object6) — скейл по Y")]
    [SerializeField] private float object6ScaleDuration = 2.3f;
    private const float Object6ScaleYEnd = 1.250896f;
    private float _object6ScaleTime = -1f;
    private float _object6ScaleX;
    private float _object6ScaleZ;

    private static readonly Vector2 Target2Default = new Vector2(2.560049f, -0.7088881f);
    private static readonly Vector2 Target3Default = new Vector2(2.68005f, 2.091111f);
    private static readonly Vector2 Target4Default = new Vector2(-2.619951f, -0.7088881f);

    private void Start()
    {
        if (target2 == Vector2.zero) target2 = Target2Default;
        if (target3 == Vector2.zero) target3 = Target3Default;
        if (target4 == Vector2.zero) target4 = Target4Default;
    }

    private void Update()
    {
        if (object1 == null || object2 == null || object3 == null || object4 == null)
            return;

        bool allActive = object1.activeInHierarchy && object2.activeInHierarchy
                         && object3.activeInHierarchy && object4.activeInHierarchy;

        if (!allActive)
            return;

        if (!_movementStarted)
        {
            _movementStarted = true;
            _object1Start = new Vector2(object1.transform.position.x, object1.transform.position.y);
            _object1StartZ = object1.transform.position.z;
            _object1Time = 0f;
            _object2Start = new Vector2(object2.transform.position.x, object2.transform.position.y);
            _object2StartZ = object2.transform.position.z;
            _object2Time = 0f;
            _object3Start = new Vector2(object3.transform.position.x, object3.transform.position.y);
            _object3StartZ = object3.transform.position.z;
            _object3Time = 0f;
            _object4Start = new Vector2(object4.transform.position.x, object4.transform.position.y);
            _object4StartZ = object4.transform.position.z;
            _object4Time = 0f;
            _elapsedTime = 0f;
            _object1OriginalScale = object1.transform.localScale;
            _object2OriginalScale = object2.transform.localScale;
            _object3OriginalScale = object3.transform.localScale;
            _object4OriginalScale = object4.transform.localScale;
            _hover1 = object1.GetComponent<UIHoverScale>();
            _hover2 = object2.GetComponent<UIHoverScale>();
            _hover3 = object3.GetComponent<UIHoverScale>();
            _hover4 = object4.GetComponent<UIHoverScale>();
            _pulse13Time = -1f;
            _pulse24Time = -1f;
            if (uiButtonToReveal != null)
            {
                if (_uiRevealCanvasGroup == null)
                    _uiRevealCanvasGroup = uiButtonToReveal.GetComponent<CanvasGroup>();
                if (_uiRevealCanvasGroup == null)
                    _uiRevealCanvasGroup = uiButtonToReveal.AddComponent<CanvasGroup>();
                uiButtonToReveal.SetActive(false);
                _uiRevealCanvasGroup.alpha = 0f;
                _uiRevealCanvasGroup.blocksRaycasts = false;
                _uiRevealTime = -1f;
            }
        }

        _elapsedTime += Time.deltaTime;

        // Об'єкт 1: дуга за 2 секунди
        if (_object1Time < 1f)
        {
            _object1Time += Time.deltaTime / object1Duration;
            _object1Time = Mathf.Clamp01(_object1Time);
            float t = _object1Time;
            // Плавний початок/кінець (smooth step)
            float smoothT = t * t * (3f - 2f * t);

            // Лінійна частина шляху
            Vector2 linear = Vector2.Lerp(_object1Start, target1, smoothT);

            // Дуга: sin(π*t) = 0 на краях, максимум посередині
            Vector2 dir = (target1 - _object1Start).normalized;
            Vector2 perpendicular = new Vector2(-dir.y, dir.x);

            // Вигинаємо дугу в бік центру екрана (0,0), щоб не вилітати за межі
            Vector2 mid = (_object1Start + target1) * 0.5f;
            Vector2 toCenter = -mid; // центр вважаємо (0,0)
            float sign = Mathf.Sign(Vector2.Dot(perpendicular, toCenter));
            if (Mathf.Approximately(sign, 0f))
                sign = 1f;
            perpendicular *= sign;

            float distance = Vector2.Distance(_object1Start, target1);
            float arc = Mathf.Sin(smoothT * Mathf.PI); // 0 → 1 → 0
            float arcMagnitude = distance * object1ArcHeight; // частка довжини = висота дуги
            Vector2 arcOffset = perpendicular * (arcMagnitude * arc);

            Vector2 pos = linear + arcOffset;
            object1.transform.position = new Vector3(pos.x, pos.y, _object1StartZ);
        }
        else
        {
            object1.transform.position = new Vector3(target1.x, target1.y, _object1StartZ);
            if (!_sound1Played) { PlayMoleculeStopSound(); _sound1Played = true; }
        }

        // Object5: скейл по Y від 0 до 1.250896 за 2 секунди при активному об'єкті
        if (object5 != null && object5.activeInHierarchy)
        {
            if (_object5ScaleTime < 0f)
            {
                _object5ScaleTime = 0f;
                Vector3 s5 = object5.transform.localScale;
                _object5ScaleX = s5.x;
                _object5ScaleZ = s5.z;
                object5.transform.localScale = new Vector3(_object5ScaleX, 0f, _object5ScaleZ);
            }
            if (_object5ScaleTime < 1f)
            {
                _object5ScaleTime += Time.deltaTime / object5ScaleDuration;
                _object5ScaleTime = Mathf.Clamp01(_object5ScaleTime);
                float smoothT5 = _object5ScaleTime * _object5ScaleTime * (3f - 2f * _object5ScaleTime);
                float scaleY5 = Mathf.Lerp(0f, Object5ScaleYEnd, smoothT5);
                object5.transform.localScale = new Vector3(_object5ScaleX, scaleY5, _object5ScaleZ);
            }
            else
            {
                object5.transform.localScale = new Vector3(_object5ScaleX, Object5ScaleYEnd, _object5ScaleZ);
            }
        }
        else
        {
            _object5ScaleTime = -1f;
        }

        // Object6: скейл по Y від 0 до 1.250896 за 2.3 секунди при активному об'єкті
        if (object6 != null && object6.activeInHierarchy)
        {
            if (_object6ScaleTime < 0f)
            {
                _object6ScaleTime = 0f;
                Vector3 s6 = object6.transform.localScale;
                _object6ScaleX = s6.x;
                _object6ScaleZ = s6.z;
                object6.transform.localScale = new Vector3(_object6ScaleX, 0f, _object6ScaleZ);
            }
            if (_object6ScaleTime < 1f)
            {
                _object6ScaleTime += Time.deltaTime / object6ScaleDuration;
                _object6ScaleTime = Mathf.Clamp01(_object6ScaleTime);
                float smoothT6 = _object6ScaleTime * _object6ScaleTime * (3f - 2f * _object6ScaleTime);
                float scaleY6 = Mathf.Lerp(0f, Object6ScaleYEnd, smoothT6);
                object6.transform.localScale = new Vector3(_object6ScaleX, scaleY6, _object6ScaleZ);
            }
            else
            {
                object6.transform.localScale = new Vector3(_object6ScaleX, Object6ScaleYEnd, _object6ScaleZ);
            }
        }
        else
        {
            _object6ScaleTime = -1f;
        }

        // Об'єкт 2: дуга за 2 секунди
        if (_object2Time < 1f)
        {
            _object2Time += Time.deltaTime / object2Duration;
            _object2Time = Mathf.Clamp01(_object2Time);
            float t = _object2Time;
            float smoothT = t * t * (3f - 2f * t);
            Vector2 linear = Vector2.Lerp(_object2Start, target2, smoothT);
            Vector2 dir = (target2 - _object2Start).normalized;
            Vector2 perpendicular = new Vector2(-dir.y, dir.x);
            Vector2 mid = (_object2Start + target2) * 0.5f;
            Vector2 toCenter = -mid;
            float sign = Mathf.Sign(Vector2.Dot(perpendicular, toCenter));
            if (Mathf.Approximately(sign, 0f)) sign = 1f;
            perpendicular *= sign;
            float distance = Vector2.Distance(_object2Start, target2);
            float arc = Mathf.Sin(smoothT * Mathf.PI);
            float arcMagnitude = distance * object2ArcHeight;
            Vector2 arcOffset = perpendicular * (arcMagnitude * arc);
            Vector2 pos = linear + arcOffset;
            object2.transform.position = new Vector3(pos.x, pos.y, _object2StartZ);
        }
        else
        {
            object2.transform.position = new Vector3(target2.x, target2.y, _object2StartZ);
            if (!_sound2Played) { PlayMoleculeStopSound(); _sound2Played = true; }
        }

        // Об'єкт 3: дуга
        if (_object3Time < 1f)
        {
            _object3Time += Time.deltaTime / object3Duration;
            _object3Time = Mathf.Clamp01(_object3Time);
            float t = _object3Time;
            float smoothT = t * t * (3f - 2f * t);
            Vector2 linear = Vector2.Lerp(_object3Start, target3, smoothT);
            Vector2 dir = (target3 - _object3Start).normalized;
            Vector2 perpendicular = new Vector2(-dir.y, dir.x);
            Vector2 mid = (_object3Start + target3) * 0.5f;
            Vector2 toCenter = -mid;
            float sign = Mathf.Sign(Vector2.Dot(perpendicular, toCenter));
            if (Mathf.Approximately(sign, 0f)) sign = 1f;
            perpendicular *= sign;
            float distance = Vector2.Distance(_object3Start, target3);
            float arc = Mathf.Sin(smoothT * Mathf.PI);
            float arcMagnitude = distance * object3ArcHeight;
            Vector2 arcOffset = perpendicular * (arcMagnitude * arc);
            Vector2 pos = linear + arcOffset;
            object3.transform.position = new Vector3(pos.x, pos.y, _object3StartZ);
        }
        else
        {
            object3.transform.position = new Vector3(target3.x, target3.y, _object3StartZ);
            if (!_sound3Played) { PlayMoleculeStopSound(); _sound3Played = true; }
        }

        // Об'єкт 4: дуга
        if (_object4Time < 1f)
        {
            _object4Time += Time.deltaTime / object4Duration;
            _object4Time = Mathf.Clamp01(_object4Time);
            float t = _object4Time;
            float smoothT = t * t * (3f - 2f * t);
            Vector2 linear = Vector2.Lerp(_object4Start, target4, smoothT);
            Vector2 dir = (target4 - _object4Start).normalized;
            Vector2 perpendicular = new Vector2(-dir.y, dir.x);
            Vector2 mid = (_object4Start + target4) * 0.5f;
            Vector2 toCenter = -mid;
            float sign = Mathf.Sign(Vector2.Dot(perpendicular, toCenter));
            if (Mathf.Approximately(sign, 0f)) sign = 1f;
            perpendicular *= sign;
            float distance = Vector2.Distance(_object4Start, target4);
            float arc = Mathf.Sin(smoothT * Mathf.PI);
            float arcMagnitude = distance * object4ArcHeight;
            Vector2 arcOffset = perpendicular * (arcMagnitude * arc);
            Vector2 pos = linear + arcOffset;
            object4.transform.position = new Vector3(pos.x, pos.y, _object4StartZ);
        }
        else
        {
            object4.transform.position = new Vector3(target4.x, target4.y, _object4StartZ);
            if (!_sound4Played) { PlayMoleculeStopSound(); _sound4Played = true; }
        }

        // Пульс масштабу: СТАРІ об'єкти 1 і 3 — через pulse13Delay секунд від старту
        if (_elapsedTime >= pulse13Delay && _pulse13Time == -1f)
        {
            _pulse13Time = 0f;
            if (_hover1 != null) _hover1.enabled = false;
            if (_hover3 != null) _hover3.enabled = false;
        }
        if (_pulse13Time >= 0f)
        {
            if (_pulse13Time < pulseDuration)
            {
                _pulse13Time += Time.deltaTime;
                float t = Mathf.Clamp01(_pulse13Time / pulseDuration);
                float mult = t < 0.5f
                    ? Mathf.Lerp(1f, pulseScaleMultiplier, t * 2f)
                    : Mathf.Lerp(pulseScaleMultiplier, 1f, (t - 0.5f) * 2f);
                object1.transform.localScale = _object1OriginalScale * mult;
                object3.transform.localScale = _object3OriginalScale * mult;
            }
            else
            {
                object1.transform.localScale = _object1OriginalScale;
                object3.transform.localScale = _object3OriginalScale;
                if (_hover1 != null) _hover1.enabled = true;
                if (_hover3 != null) _hover3.enabled = true;
                _pulse13Time = -2f;
            }
        }

        // Пульс масштабу: СТАРІ об'єкти 2 і 4 — через pulse24Delay секунд від старту
        if (_elapsedTime >= pulse24Delay && _pulse24Time == -1f)
        {
            _pulse24Time = 0f;
            if (_hover2 != null) _hover2.enabled = false;
            if (_hover4 != null) _hover4.enabled = false;
        }
        if (_pulse24Time >= 0f)
        {
            if (_pulse24Time < pulseDuration)
            {
                _pulse24Time += Time.deltaTime;
                float t = Mathf.Clamp01(_pulse24Time / pulseDuration);
                float mult = t < 0.5f
                    ? Mathf.Lerp(1f, pulseScaleMultiplier, t * 2f)
                    : Mathf.Lerp(pulseScaleMultiplier, 1f, (t - 0.5f) * 2f);
                object2.transform.localScale = _object2OriginalScale * mult;
                object4.transform.localScale = _object4OriginalScale * mult;
            }
            else
            {
                object2.transform.localScale = _object2OriginalScale;
                object4.transform.localScale = _object4OriginalScale;
                if (_hover2 != null) _hover2.enabled = true;
                if (_hover4 != null) _hover4.enabled = true;
                _pulse24Time = -2f;
            }
        }

        // UI-кнопка: плавно з'являється через 2.5 сек
        if (uiButtonToReveal != null && _uiRevealCanvasGroup != null)
        {
            if (_elapsedTime >= uiRevealDelay && _uiRevealTime == -1f)
            {
                uiButtonToReveal.SetActive(true);
                _uiRevealTime = 0f;
            }
            if (_uiRevealTime >= 0f)
            {
                if (_uiRevealTime < uiRevealDuration)
                {
                    _uiRevealTime += Time.deltaTime;
                    float t = Mathf.Clamp01(_uiRevealTime / uiRevealDuration);
                    float smoothT = t * t * (3f - 2f * t);
                    _uiRevealCanvasGroup.alpha = smoothT;
                }
                else
                {
                    _uiRevealCanvasGroup.alpha = 1f;
                    _uiRevealCanvasGroup.blocksRaycasts = true;
                    _uiRevealTime = -2f;
                }
            }
        }
    }

    private void PlayMoleculeStopSound()
    {
        if (moleculeStopSound == null) return;
        AudioSource.PlayClipAtPoint(moleculeStopSound, Camera.main != null ? Camera.main.transform.position : Vector3.zero, moleculeStopSoundVolume);
    }
}
