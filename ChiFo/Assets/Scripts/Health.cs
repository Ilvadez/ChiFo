using UnityEngine;
using System;

public class Health : MonoBehaviour, IDamagable
{
    [SerializeField] private HealthData _healthData;
    [SerializeField] public DeathType Type;
    public event Action OnTakeDamage;
    public static event Action<DeathType> OnDeath;
    private int _currentHealth;

    void Awake()
    {
        _currentHealth = _healthData.MaxHealth;
    }
    public void TakeDamage(int damage)
    {
        _currentHealth -= damage;
        if (_currentHealth <= 0)
        {
            OnDeath?.Invoke(Type);
        }
        OnTakeDamage?.Invoke();
    }

}
public enum DeathType
{
    Player,
    Enemy
}
