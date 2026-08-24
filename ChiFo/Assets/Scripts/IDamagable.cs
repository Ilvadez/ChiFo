using UnityEngine.Events;

public interface IDamagable
{
    public event UnityAction OnTakeDamage;
    public void TakeDamage(int damage);
}

