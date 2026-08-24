using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour, IDamagable
{
    [SerializeField] private HealthData _healthData;
    public event UnityAction OnTakeDamage;
    private int _currentHealth;

    void Awake()
    {
        _currentHealth = _healthData.MaxHealth;
    }
    public void TakeDamage(int damage)
    {
        _currentHealth -= damage;
        if(_currentHealth <= 0)
        {
            Time.timeScale = 0;
        }
        OnTakeDamage?.Invoke();
    }

}

