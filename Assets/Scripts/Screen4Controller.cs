using System.Collections;
using UnityEngine;

/// <summary>
/// Управление экраном 4. Сюда можно добавлять логику по мере необходимости.
/// </summary>
public class Screen4Controller : MonoBehaviour
{
    [Header("Активные элементы (назначь в инспекторе)")]
    public GameObject activeElement1;
    public GameObject activeElement2;
    public GameObject activeElement3;
    public GameObject activeElement4;
    public GameObject activeElement5;
    public GameObject activeElement6;
    public GameObject activeElement7;
    public GameObject activeElement8;

    [Header("Ещё 4 объекта (назначь в инспекторе)")]
    public GameObject inactiveObject1;
    public GameObject inactiveObject2;
    public GameObject inactiveObject3;
    public GameObject inactiveObject4;

    [Header("4 коннектора (назначь в инспекторе)")]
    public GameObject connector1;
    public GameObject connector2;
    public GameObject connector3;
    public GameObject connector4;

    [Header("Таргеты (проверка при отпускании драга)")]
    [Tooltip("Объекты-цели. Если отпустить активный элемент в пределах радиуса от таргета — сработает триггер.")]
    public GameObject[] targets;
    [SerializeField] private float targetTriggerRadius = 1f;

    [Header("Звуки драга на 4 экране")]
    [Tooltip("Воспроизводится, когда начинают тянуть активный 3D-объект.")]
    [SerializeField] private AudioClip beginDragSound;
    [SerializeField] [Range(0f, 1f)] private float beginDragSoundVolume = 1f;
    [Tooltip("Воспроизводится, когда перетащенный элемент отпускают на цель.")]
    [SerializeField] private AudioClip dropOnTargetSound;
    [SerializeField] [Range(0f, 1f)] private float dropOnTargetSoundVolume = 1f;

    [Header("Результат игры (опционально)")]
    [Tooltip("Назначь GameResultController, чтобы при заполнении целей менялась картинка. Если пусто — ищется в сцене.")]
    [SerializeField] private GameResultController gameResultController;

    [Header("Цвет при заполнении цели 1 (объект на цели, неактивный 1, коннектор 1)")]
    [Tooltip("Цвет #00FF63, прозрачность 48 (0–255).")]
    [SerializeField] private Color highlightColor = new Color(0f, 1f, 99f / 255f, 48f / 255f);

    [Header("Исчезновение не поставленных активных (пульс до нуля)")]
    [SerializeField] private float disappearTotalDuration = 1.2f;
    [SerializeField] private float pulseScaleMax = 1.4f;
    [Tooltip("Доля времени на увеличение (остальное — сжатие до нуля), 0–1")]
    [SerializeField] [Range(0.1f, 0.5f)] private float pulseUpFraction = 0.25f;

    [Header("Вращение коннекторов после появления Canvas 2/3")]
    [Tooltip("Задержка между началом вращения коннекторов (сек). Коннектор 1 стартует сразу, затем 2, 3, 4 с этой паузой.")]
    [SerializeField] private float connectorRotationDelay = 0.8f;
    [Tooltip("Скорость вращения вокруг оси Y (градусов в секунду)")]
    [SerializeField] private float connectorRotationSpeed = 30f;

    [Header("Разпад при проигрыше (Canvas 3)")]
    [Tooltip("Импульс разлета для всех собранных элементов (Transform children у коннекторов).")]
    [SerializeField] private float loseBreakImpulse = 6f;
    [Tooltip("Дополнительный вертикальный импульс вверх/вниз при распаде.")]
    [SerializeField] private float loseBreakVerticalImpulse = 2.5f;
    [Tooltip("Сила вращения (torque) при распаде.")]
    [SerializeField] private float loseBreakTorque = 4f;

    /// <summary>Цвет подсветки при правильной паре (#00FF63).</summary>
    private static readonly Color HighlightColorGreen = new Color(0f, 1f, 99f / 255f, 48f / 255f);
    /// <summary>Цвет при неправильной паре: A без T или G без C (#FF00D9).</summary>
    private static readonly Color WrongPairColor = new Color(1f, 0f, 217f / 255f, 48f / 255f);

    private bool _connector1Highlighted;
    private bool _connector2Highlighted;
    private bool _connector3Highlighted;
    private bool _connector4Highlighted;
    private bool _connector1WrongPair;
    private bool _connector2WrongPair;
    private bool _connector3WrongPair;
    private bool _connector4WrongPair;
    private bool _resultNotified;
    private bool _hasAnyWrongPair;
    private readonly System.Collections.Generic.List<Transform> _rotatingConnectors = new System.Collections.Generic.List<Transform>();

    /// <summary>Последняя буква в названии объекта (верхний регистр), иначе '\0'.</summary>
    private static char GetLastLetter(string name)
    {
        if (string.IsNullOrEmpty(name)) return '\0';
        string s = name.Trim();
        if (s.Length == 0) return '\0';
        return char.ToUpperInvariant(s[s.Length - 1]);
    }

    /// <summary>Неправильная пара: один конец A — второй не T; или один G — второй не C.</summary>
    private static bool IsWrongPair(char c1, char c2)
    {
        return (c1 == 'A' && c2 != 'T') || (c2 == 'A' && c1 != 'T')
            || (c1 == 'G' && c2 != 'C') || (c2 == 'G' && c1 != 'C');
    }

    private void Start()
    {
        Subscribe(activeElement1);
        Subscribe(activeElement2);
        Subscribe(activeElement3);
        Subscribe(activeElement4);
        Subscribe(activeElement5);
        Subscribe(activeElement6);
        Subscribe(activeElement7);
        Subscribe(activeElement8);
    }

    private void Subscribe(GameObject go)
    {
        if (go == null) return;
        var fd = go.GetComponent<FloatingDraggable>();
        if (fd == null)
            fd = go.AddComponent<FloatingDraggable>();
        fd.OnDropped += OnActiveDropped;
        fd.DragStarted += PlayBeginDragSound;
    }

    private void OnActiveDropped(FloatingDraggable draggable, Vector3 dropPosition)
    {
        if (targets == null) return;
        foreach (GameObject target in targets)
        {
            if (target == null) continue;
            float dist = Vector3.Distance(target.transform.position, dropPosition);
            if (dist <= targetTriggerRadius)
            {
                OnActiveElementReachedTarget(draggable.gameObject, target);
                return;
            }
        }
    }

    /// <summary>Вызывается, когда активный элемент отпустили рядом с таргетом: объект резко встаёт на место таргета и перестаёт двигаться, таргет выключается.</summary>
    public virtual void OnActiveElementReachedTarget(GameObject activeElement, GameObject target)
    {
        Vector3 targetPosition = target.transform.position;
        activeElement.transform.position = targetPosition;

        var fd = activeElement.GetComponent<FloatingDraggable>();
        if (fd != null)
        {
            fd.SnapToPositionAndStop(targetPosition);
            fd.enabled = false;
        }

        target.SetActive(false);

        if (targets == null) return;
        int index = System.Array.IndexOf(targets, target);
        if (index < 0) return;

        GameObject connector = null;
        GameObject inactiveObj = null;
        switch (index)
        {
            case 0: connector = connector1; inactiveObj = inactiveObject1; break;
            case 1: connector = connector2; inactiveObj = inactiveObject2; break;
            case 2: connector = connector3; inactiveObj = inactiveObject3; break;
            case 3: connector = connector4; inactiveObj = inactiveObject4; break;
        }

        char lastActive = GetLastLetter(activeElement.name);
        char lastInactive = inactiveObj != null ? GetLastLetter(inactiveObj.name) : '\0';
        bool wrongPair = IsWrongPair(lastActive, lastInactive);
        if (wrongPair) _hasAnyWrongPair = true;
        Color color = wrongPair ? WrongPairColor : HighlightColorGreen;

        SetHighlightColor(activeElement, color);
        if (inactiveObj != null) SetHighlightColor(inactiveObj, color);
        if (connector != null) SetHighlightColor(connector, color);

        PlayDropOnTargetSound();

        switch (index)
        {
            case 0: _connector1Highlighted = true; _connector1WrongPair = wrongPair; break;
            case 1: _connector2Highlighted = true; _connector2WrongPair = wrongPair; break;
            case 2: _connector3Highlighted = true; _connector3WrongPair = wrongPair; break;
            case 3: _connector4Highlighted = true; _connector4WrongPair = wrongPair; break;
        }
        // Два 3D-объекта (поставленный активный и соответствующий неактивный) становятся дочерними у коннектора
        if (connector != null)
        {
            activeElement.transform.SetParent(connector.transform, true);
            if (inactiveObj != null) inactiveObj.transform.SetParent(connector.transform, true);
        }

        // Замена картинки в RawImage только когда все 4 коннектора поменяли цвет
        if (!_resultNotified && _connector1Highlighted && _connector2Highlighted && _connector3Highlighted && _connector4Highlighted)
        {
            _resultNotified = true;
            GameResultController resultController = gameResultController != null
                ? gameResultController
                : FindObjectOfType<GameResultController>(true);
            if (resultController != null)
            {
                if (gameResultController == null && !resultController.gameObject.activeInHierarchy)
                    resultController.gameObject.SetActive(true);
                resultController.OnResultCanvasShowing += OnResultCanvasShown;
                resultController.StartImageTransition(isWin: !_hasAnyWrongPair);
            }
            StartCoroutine(DisappearUnplacedActivesRoutine());
        }
    }

    private System.Collections.Generic.List<GameObject> GetUnplacedActives()
    {
        var list = new System.Collections.Generic.List<GameObject>();
        GameObject[] actives = { activeElement1, activeElement2, activeElement3, activeElement4, activeElement5, activeElement6, activeElement7, activeElement8 };
        foreach (GameObject go in actives)
        {
            if (go == null || !go.activeInHierarchy) continue;
            var fd = go.GetComponent<FloatingDraggable>();
            if (fd != null && fd.enabled) list.Add(go);
        }
        return list;
    }

    private IEnumerator DisappearUnplacedActivesRoutine()
    {
        var unplaced = GetUnplacedActives();
        if (unplaced.Count == 0) yield break;

        var baseScales = new System.Collections.Generic.List<Vector3>();
        for (int i = 0; i < unplaced.Count; i++)
        {
            GameObject go = unplaced[i];
            if (go == null) { baseScales.Add(Vector3.one); continue; }
            var fd = go.GetComponent<FloatingDraggable>();
            if (fd != null) fd.enabled = false;
            Vector3 baseScale = go.transform.localScale;
            if (baseScale.x <= 0f && baseScale.y <= 0f && baseScale.z <= 0f) baseScale = Vector3.one;
            baseScales.Add(baseScale);
        }

        float elapsed = 0f;
        while (elapsed < disappearTotalDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / disappearTotalDuration);

            float s;
            if (t <= pulseUpFraction)
            {
                float u = pulseUpFraction > 0f ? t / pulseUpFraction : 1f;
                s = Mathf.Lerp(1f, pulseScaleMax, u);
            }
            else
            {
                float u = (t - pulseUpFraction) / (1f - pulseUpFraction);
                s = Mathf.Lerp(pulseScaleMax, 0f, u);
            }

            for (int i = 0; i < unplaced.Count; i++)
            {
                if (unplaced[i] == null) continue;
                unplaced[i].transform.localScale = baseScales[i] * s;
            }
            yield return null;
        }

        for (int i = 0; i < unplaced.Count; i++)
        {
            if (unplaced[i] != null)
            {
                unplaced[i].transform.localScale = Vector3.zero;
                unplaced[i].SetActive(false);
            }
        }
    }

    /// <summary>Вызывается при появлении Canvas 2 или 3: запускает вращение коннекторов и через 3 сек — ShowScreen5().</summary>
    private void OnResultCanvasShown()
    {
        if (_hasAnyWrongPair)
            BreakApartOnLose();
        else
            StartConnectorRotation();
        StartCoroutine(DelayedShowScreen5Routine());
    }

    /// <summary>
    /// При проигрыше: отцепляем все "поставленные" элементы от коннекторов и включаем им физику,
    /// чтобы они распались и попадали (включая элементы из правильных пар).
    /// </summary>
    private void BreakApartOnLose()
    {
        GameObject[] connectors = { connector1, connector2, connector3, connector4 };
        foreach (GameObject connector in connectors)
        {
            if (connector == null) continue;

            Vector3 connectorPos = connector.transform.position;

            // Забираем список детей сразу, чтобы безопасно менять иерархию.
            Transform[] children = new Transform[connector.transform.childCount];
            for (int i = 0; i < connector.transform.childCount; i++)
                children[i] = connector.transform.GetChild(i);

            for (int i = 0; i < children.Length; i++)
            {
                Transform child = children[i];
                if (child == null) continue;

                // Оставляем world-позиции/поворот как есть при отвязке.
                child.SetParent(null, true);

                Rigidbody rb = child.GetComponent<Rigidbody>();
                if (rb == null)
                    rb = child.gameObject.AddComponent<Rigidbody>();

                rb.isKinematic = false;
                rb.useGravity = true;

                // Легко отключаем трение, чтобы разлет был заметнее.
                rb.drag = 0.05f;
                rb.angularDrag = 0.05f;

                Vector3 toChild = child.position - connectorPos;
                if (toChild.sqrMagnitude < 0.0001f)
                    toChild = Random.insideUnitSphere;

                Vector3 dir = toChild.normalized;
                Vector3 impulse = dir * loseBreakImpulse + Vector3.down * (loseBreakVerticalImpulse * 0.5f) + Vector3.up * (loseBreakVerticalImpulse * 0.5f);
                rb.AddForce(impulse, ForceMode.Impulse);

                Vector3 torque = Random.insideUnitSphere * loseBreakTorque;
                rb.AddTorque(torque, ForceMode.Impulse);
            }
        }
    }

    /// <summary>Ждём 8 секунд после появления Canvas 2/3, затем вызываем GameManager.ShowScreen5().</summary>
    private IEnumerator DelayedShowScreen5Routine()
    {
        yield return new WaitForSeconds(8f);
        GameManager gm = FindObjectOfType<GameManager>();
        if (gm != null)
            gm.ShowScreen5();
    }

    /// <summary>Запускает вращение коннекторов по очереди с задержкой connectorRotationDelay.</summary>
    private void StartConnectorRotation()
    {
        StartCoroutine(ConnectorRotationRoutine());
    }

    private IEnumerator ConnectorRotationRoutine()
    {
        _rotatingConnectors.Clear();
        float delay = Mathf.Max(0f, connectorRotationDelay);
        GameObject[] connectors = { connector1, connector2, connector3, connector4 };
        bool[] wrongPair = { _connector1WrongPair, _connector2WrongPair, _connector3WrongPair, _connector4WrongPair };
        for (int i = 0; i < connectors.Length; i++)
        {
            if (i > 0)
                yield return new WaitForSeconds(delay);
            if (connectors[i] != null && !wrongPair[i])
                _rotatingConnectors.Add(connectors[i].transform);
        }
    }

    private void Update()
    {
        if (_rotatingConnectors.Count == 0) return;
        float angle = -connectorRotationSpeed * Time.deltaTime; // в обратную сторону
        for (int i = _rotatingConnectors.Count - 1; i >= 0; i--)
        {
            Transform t = _rotatingConnectors[i];
            if (t == null) { _rotatingConnectors.RemoveAt(i); continue; }
            t.Rotate(0f, angle, 0f, Space.World);
        }
    }

    /// <summary>Ставит цвет подсветки только рендерерам самого объекта (без дочерних).</summary>
    public void SetHighlightColor(GameObject go) => SetHighlightColor(go, HighlightColorGreen);

    /// <summary>Ставит заданный цвет рендерерам самого объекта (без дочерних).</summary>
    public void SetHighlightColor(GameObject go, Color colorToApply)
    {
        if (go == null) return;
        Renderer[] renderers = go.GetComponents<Renderer>();
        foreach (Renderer r in renderers)
        {
            Material[] mats = r.materials;
            for (int i = 0; i < mats.Length; i++)
            {
                Material mat = mats[i];
                if (mat == null) continue;
                if (mat.HasProperty("_BaseColor"))
                    mat.SetColor("_BaseColor", colorToApply);
                if (mat.HasProperty("_Color"))
                    mat.SetColor("_Color", colorToApply);
            }
        }
    }

    private void PlayDropOnTargetSound()
    {
        if (dropOnTargetSound == null) return;
        AudioSource.PlayClipAtPoint(dropOnTargetSound, Camera.main != null ? Camera.main.transform.position : Vector3.zero, dropOnTargetSoundVolume);
    }

    private void PlayBeginDragSound(FloatingDraggable _)
    {
        if (beginDragSound == null) return;
        AudioSource.PlayClipAtPoint(beginDragSound, Camera.main != null ? Camera.main.transform.position : Vector3.zero, beginDragSoundVolume);
    }
}
