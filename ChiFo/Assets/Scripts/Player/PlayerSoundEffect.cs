using UnityEngine;

public class PlayerSoundEffect : MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;

    public Audio Audio {get; private set;}

    void Awake()
    {
        Audio = new Audio(_audioSource);
    }
}
