using UnityEngine;

public class PlayerSoundEffect : MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioData _getDamageAudio;
    private IDamagable _health;
    public Audio Audio { get; private set; }
    void Awake()
    {
        Audio = new Audio(_audioSource);
        _health = GetComponent<IDamagable>();
    }
    void OnEnable()
    {
        _health.OnTakeDamage += DamageSoundEffect;
    }
    void OnDisable()
    {
        _health.OnTakeDamage -= DamageSoundEffect;
    }
    public void DamageSoundEffect()
    {
        Audio.PlayOneShot(_getDamageAudio.AudioClip, _getDamageAudio.AudioVolume,
        _getDamageAudio.AudioPitch);
    }
}
