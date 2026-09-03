using UnityEngine;

[CreateAssetMenu(fileName = "DamageData", menuName = "Data/DamageData")]
public class DamageData : ScriptableObject
{
    [SerializeField] private int _damage;
    [SerializeField] private float _knockBackForce;
    public float KnockBackForce => _knockBackForce;
    public int Damage => _damage;
}