using UnityEngine;

[CreateAssetMenu(fileName = "AudioData", menuName = "Data/AudioData")]
public class AudioData : ScriptableObject
{
    [SerializeField] private AudioClip _audioClip;
    [SerializeField] private float _audioVolume;
    [SerializeField] private float _audioPitch;
    public float AudioPitch => _audioPitch;
    public float AudioVolume => _audioVolume;
    public AudioClip AudioClip => _audioClip;

}