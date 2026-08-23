using UnityEngine;

[CreateAssetMenu(fileName = "MovementStateData", menuName = "Data/MovementData")]
public class MovementAttackStateData : ScriptableObject
{
    [Header("MovementData")]
    [SerializeField] private float _stopDistance;
    [SerializeField] private float _movementSpeed;
    [SerializeField] private float _rotationTime;
    [SerializeField] private float _angleThreshold;
    [Header("ShotData")]
    [SerializeField] private float _firaRate;
    [SerializeField] private Vector2[] _positionBulletPrefab;
    [SerializeField] private float[] _rotationBulletPrefab;
    [SerializeField] private GameObject _bulletPrefab;
    [Header("Sound")]
    [SerializeField] private AudioData _audioData;
    [Header("Overall")]
    [SerializeField] private int _actionWeight;
    public AudioData AudioData => _audioData;
    public Vector2[] PositionBullets => _positionBulletPrefab;
    public float[] RotationBullets => _rotationBulletPrefab;
    public GameObject BulletPrefab => _bulletPrefab;
    public float FireRate => _firaRate;
    public int ActionWeight => _actionWeight;
    public float AngleThreshold => _angleThreshold;
    public float RotationTime => _rotationTime;
    public float MovementSpeed => _movementSpeed;
    public float StopDistance => _stopDistance;
}
