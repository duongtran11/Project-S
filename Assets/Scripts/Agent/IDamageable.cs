using System;

public interface IDamageable
{
    float MaxHealth { get; set; }
    float CurrentHealth { get; set; }
    Action<float> OnHealthChanged { get; set; }
    void OnHit(int damage);
}