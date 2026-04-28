using UnityEngine;

public class DnaRotating : MonoBehaviour
{
    [Header("Вращение")]
    [Tooltip("Скорость вращения в градусах в секунду. Отрицательное значение — обратное направление.")]
    [SerializeField] private float rotationSpeed = 15f;

    [Tooltip("Ось вращения: X, Y или Z (в локальных координатах объекта).")]
    [SerializeField] private RotationAxis axis = RotationAxis.Y;

    private Vector3 _axisVector;

    public enum RotationAxis
    {
        X,
        Y,
        Z
    }

    private void Start()
    {
        _axisVector = axis switch
        {
            RotationAxis.X => Vector3.right,
            RotationAxis.Y => Vector3.up,
            RotationAxis.Z => Vector3.forward,
            _ => Vector3.up
        };
    }

    private void Update()
    {
        transform.Rotate(_axisVector, rotationSpeed * Time.deltaTime);
    }
}
