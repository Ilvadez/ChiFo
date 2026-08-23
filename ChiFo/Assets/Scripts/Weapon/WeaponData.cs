using UnityEngine;

[CreateAssetMenu(menuName = "Data/WeaponStat")]
public class WeaponData: ScriptableObject
{
    [SerializeField] private float _fireRate;
    [SerializeField] private int _maxCapacityPool;
    [SerializeField] private AudioData _audioData;
    // [SerializeField] private AudioClip _audioShotClip;
    // [SerializeField] private float _audioVolume;
    // [SerializeField] private float _audioPitch;
    // public float AudioPitch => _audioPitch;
    // public float AudioVolume => _audioVolume;
    // public AudioClip AudioShotClip => _audioShotClip;
    public AudioData AudioData => _audioData;
    public float FireRate => _fireRate;
    public int MaxCapacityPool => _maxCapacityPool;
}
