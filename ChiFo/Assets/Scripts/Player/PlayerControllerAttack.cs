using UnityEngine;

[RequireComponent(typeof(PlayerInputHandler))]
public class PlayerControllerAttack : MonoBehaviour
{
    [SerializeField] private Transform _muzzlePoint;
    [SerializeField] private AudioSource _audioSourceWeapon;
    [SerializeField] private Weapon _weapon;
    private PlayerInputHandler _input;
    private PlayerSoundEffect _audio;
    void Awake()
    {
        _input = GetComponent<PlayerInputHandler>();
        _audio = GetComponent<PlayerSoundEffect>();
        if(_weapon == null)
        {
            _weapon = _muzzlePoint.GetComponent<Weapon>();
        }
    }
    void Update()
    {
        if(_input.IsAttack)
        {
            _weapon.Shoot(_audio.Audio);
        }
    }
}
