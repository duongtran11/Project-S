using UnityEngine;

public class AttackHit : MonoBehaviour
{
    public int Damage;
    void OnTriggerEnter2D(Collider2D collision)
    {
        IDamageable damageable = collision.GetComponent<IDamageable>();
        if (damageable != null)
        {
            damageable.OnHit(Damage);
        }
    }
}
