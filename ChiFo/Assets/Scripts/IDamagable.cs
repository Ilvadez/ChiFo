using System;

public interface IDamagable
{
    public event Action OnTakeDamage;
    public void TakeDamage(int damage);
}

