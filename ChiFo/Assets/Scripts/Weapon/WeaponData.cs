using UnityEngine;

[CreateAssetMenu(menuName = "Data/WeaponStat")]
public class WeaponData: ScriptableObject
{
    [SerializeField] private float _fireRate;
    [SerializeField] private int _maxCapacityPool;
    public float FireRate => _fireRate;
    public int MaxCapacityPool => _maxCapacityPool;
}