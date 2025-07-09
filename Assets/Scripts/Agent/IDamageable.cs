using System;

public interface IDamageable
{
    float MaxHealth { get; set; }
    float CurrentHealth { get; set; }
    bool IsAlive { get; set; }
    Action<float> OnHealthChanged { get; set; }
    void OnHit(int damage);
}