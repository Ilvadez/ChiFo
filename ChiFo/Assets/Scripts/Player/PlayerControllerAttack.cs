using UnityEngine;

[RequireComponent(typeof(PlayerInputHandler))]
public class PlayerControllerAttack : MonoBehaviour
{
    [SerializeField] private Transform _muzzlePoint;
    [SerializeField] private Weapon _weapon;
    private PlayerInputHandler _input;

    void Awake()
    {
        _input = GetComponent<PlayerInputHandler>();
        if(_weapon == null)
        {
            _weapon = _muzzlePoint.GetComponent<Weapon>();
        }
    }
    void Update()
    {
        if(_input.IsAttack)
        {
            _weapon.Shoot();
        }
    }
}
