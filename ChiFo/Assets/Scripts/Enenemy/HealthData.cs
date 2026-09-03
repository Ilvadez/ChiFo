using UnityEngine;

[CreateAssetMenu(fileName = "HealthData", menuName = "Data/HealthData")]
public class HealthData : ScriptableObject
{
    [SerializeField] private int _maxHealth;
    public int MaxHealth => _maxHealth;
}