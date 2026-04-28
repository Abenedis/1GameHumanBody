using System;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 3D-объект медленно плавает вокруг своей позиции. При перетаскивании следует за указателем;
/// при отпускании возвращается в точку, откуда начался драг.
/// Нужен Collider на объекте (или на дочернем). Драг через мышь — без Physics Raycaster.
/// </summary>
public class FloatingDraggable : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Плавание (сразу при активации, только XY)")]
    [SerializeField] private float floatAmplitude = 0.5f;
    [SerializeField] private float floatSpeed = 0.6f;
    [Tooltip("Случайное смещение фазы для каждого элемента")]
    [SerializeField] private float noiseSeed = 0f;

    [Header("Драг (плоскость экрана)")]
    [Tooltip("Камера для перевода экранной позиции в мир. Пусто = Main Camera")]
    [SerializeField] private Camera dragCamera;
    [SerializeField] private float dragPlaneDistance = 10f;

    [Header("Возврат после драга")]
    [SerializeField] private float returnDuration = 0.25f;

    private Vector3 _restPosition;
    private bool _isDragging;
    private Vector3 _dragStartPosition;
    private float _returnT = 1f;
    private Vector3 _returnStart;
    private Vector3 _returnEnd;
    private float _baseSeed;
    private Plane _dragPlane;

    private void Awake()
    {
        if (dragCamera == null)
            dragCamera = Camera.main;
        _baseSeed = noiseSeed != 0f ? noiseSeed : GetInstanceID() % 1000f;
    }

    private void Start()
    {
        CaptureRestPosition();
    }

    private void OnEnable()
    {
        CaptureRestPosition();
    }

    private void CaptureRestPosition()
    {
        _restPosition = transform.position;
    }

    public void SetRestPosition(Vector3 worldPosition)
    {
        _restPosition = worldPosition;
    }

    /// <summary>Резко ставит объект в позицию и сбрасывает анимацию возврата (после этого компонент можно отключить).</summary>
    public void SnapToPositionAndStop(Vector3 worldPosition)
    {
        transform.position = worldPosition;
        _restPosition = worldPosition;
        _isDragging = false;
        _returnT = 1f;
    }

    private Camera GetCamera()
    {
        if (dragCamera != null) return dragCamera;
        return Camera.main;
    }

    private void Update()
    {
        // Во время драга не двигаем — только при отпускании вернём в точку начала драга
        if (_isDragging) return;

        // Плавный возврат в точку, откуда начали драг
        if (_returnT < 1f)
        {
            _returnT += Time.deltaTime / Mathf.Max(0.001f, returnDuration);
            _returnT = Mathf.Clamp01(_returnT);
            float smooth = _returnT * _returnT * (3f - 2f * _returnT);
            transform.position = Vector3.Lerp(_returnStart, _returnEnd, smooth);
            return;
        }

        // Хаотичное плавание вокруг своей позиции (только XY), сразу как объект активен
        float t = Time.unscaledTime * floatSpeed + _baseSeed;
        float nx = (Mathf.PerlinNoise(t * 0.7f, _baseSeed * 0.1f) - 0.5f) * 2f;
        float ny = (Mathf.PerlinNoise(_baseSeed * 0.1f, t * 0.7f + 100f) - 0.5f) * 2f;
        Vector3 offset = new Vector3(nx, ny, 0f) * floatAmplitude;
        transform.position = _restPosition + offset;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        BeginDragInternal();
    }

    public void OnDrag(PointerEventData eventData)
    {
        Camera cam = GetCamera();
        if (cam == null) return;
        Ray ray = cam.ScreenPointToRay(eventData.position);
        if (_dragPlane.Raycast(ray, out float enter))
        {
            Vector3 hit = ray.GetPoint(enter);
            transform.position = new Vector3(hit.x, hit.y, _dragStartPosition.z);
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        EndDragInternal();
    }

    // Драг через мышь — работает без EventSystem/Physics Raycaster, нужен только Collider
    private void OnMouseDown()
    {
        BeginDragInternal();
    }

    private void OnMouseDrag()
    {
        Camera cam = GetCamera();
        if (cam == null) return;
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (_dragPlane.Raycast(ray, out float enter))
        {
            Vector3 hit = ray.GetPoint(enter);
            transform.position = new Vector3(hit.x, hit.y, _dragStartPosition.z);
        }
    }

    private void OnMouseUp()
    {
        EndDragInternal();
    }

    private void BeginDragInternal()
    {
        DragStarted?.Invoke(this);
        _isDragging = true;
        _returnT = 1f;
        _dragStartPosition = transform.position;
        Camera cam = GetCamera();
        if (cam != null)
            _dragPlane = new Plane(-cam.transform.forward, _dragStartPosition);
    }

    private void EndDragInternal()
    {
        _isDragging = false;
        Vector3 dropPosition = transform.position;
        _restPosition = _dragStartPosition;
        _returnStart = dropPosition;
        _returnEnd = _dragStartPosition;
        _returnT = 0f;
        OnDropped?.Invoke(this, dropPosition);
    }

    /// <summary>Вызывается при отпускании драга: (this, позиция отпускания).</summary>
    public event Action<FloatingDraggable, Vector3> OnDropped;

    /// <summary>Вызывается при начале драга (клик по объекту и начало перетаскивания).</summary>
    public event Action<FloatingDraggable> DragStarted;
}
