using UnityEngine;

public class Audio
{
    private AudioSource _audioSource;

    public Audio(AudioSource audioSource)
    {
        _audioSource = audioSource;
    }

    public void PlayOneShot(AudioClip clip, float volume, float pitch)
    {
        _audioSource.pitch = pitch;
        _audioSource.PlayOneShot(clip, volume);
    }
}
