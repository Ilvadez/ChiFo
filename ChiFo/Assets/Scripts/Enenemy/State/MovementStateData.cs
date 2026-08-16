using UnityEngine;

[CreateAssetMenu(fileName = "MovementStateData", menuName = "Data/MovementData")]
public class MovementStateData : ScriptableObject
{
    [SerializeField] private float _stopDistance;
    [SerializeField] private float _movementSpeed;
    [SerializeField] private float _rotationTime;
    [SerializeField] private float _angleThreshold;
    [SerializeField] private int _actionWeight;
    public int ActionWeight => _actionWeight;
    public float AngleThreshold => _angleThreshold;
    public float RotationTime => _rotationTime;
    public float MovementSpeed => _movementSpeed;
    public float StopDistance => _stopDistance;
}
