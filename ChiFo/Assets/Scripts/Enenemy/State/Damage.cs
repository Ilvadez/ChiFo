using UnityEngine;

[CreateAssetMenu(fileName = "DamageData", menuName = "Data/DamageData")]
public class DamageData: ScriptableObject
{
    [SerializeField] private int _damage;
    public int Damage => _damage;
}