using UnityEngine;

[CreateAssetMenu(fileName = "LaserData", menuName = "Data/LaserData")]
public class LaserData : ScriptableObject
{
    [SerializeField] private Vector2[] _pointPosition;
    [SerializeField] private float _width;
    [SerializeField] private Color32 _color32;
    [SerializeField] private float _timeToAttack;
    [SerializeField] private float _laserLifeTime;
    [SerializeField] private int _actionWeigth;
    [SerializeField] private float _attackDelay;
    [SerializeField] private float _rotationTime;
    [Header("Animation")]
    [SerializeField] private AnimationCurve _widthCurve;
    [SerializeField] private float _maxStrengthShake;
    [SerializeField] private Transform _chargedCircle;
    [SerializeField] private Vector3 _radiusCircle;
    [Header("Sound")]
    [SerializeField] private AudioData _audioRealeseLase;
    [SerializeField] private AudioData _audioLaserCharge;
    public Vector3 RadiusCircle => _radiusCircle;
    public Transform ChargedCircle => _chargedCircle;
    public AudioData RealeseLaser => _audioRealeseLase;
    public AudioData SoundChargeLaser => _audioLaserCharge;
    public float MaxStrengthShake => _maxStrengthShake;
    public AnimationCurve WidthCurve => _widthCurve;
    public float RotationTime => _rotationTime;
    public float AttackDelay => _attackDelay;
    public int ActionWeight => _actionWeigth;
    public Vector2[] PointsPosition => _pointPosition;
    public float Width => _width;
    public Color32 Color32 => _color32;
    public float TimeToAttack => _timeToAttack;
    public float LaserLifeTime => _laserLifeTime;

}
