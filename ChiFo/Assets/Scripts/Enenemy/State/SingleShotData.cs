using UnityEngine;
[CreateAssetMenu(fileName = "SingleShotData", menuName = "Data/SingleShotData")]
public class SingleShotData : ScriptableObject
{
    [SerializeField] private Transform _firePoint;
    [SerializeField] private int _actionWeight;
    [SerializeField] private GameObject _prefabSingleShot;
    [SerializeField] private float _coolDown;
    [SerializeField, Range(0f, 1f)] private float _angleThreshold;
    [SerializeField] private float _rotationTime;
    [Header("Sound")]
    [SerializeField] private AudioData _audioData;
    public AudioData AudioData => _audioData;
    public int ActionWeight => _actionWeight;
    public Transform FirePoint => _firePoint;
    public GameObject PrefabSingleShot => _prefabSingleShot;
    public float CoolDown => _coolDown;
    public float AngleThreshold => _angleThreshold;
    public float RotationTime => _rotationTime;

    public void SetFirePoint(Transform firePoint)
    {
        _firePoint = firePoint;
    }
}