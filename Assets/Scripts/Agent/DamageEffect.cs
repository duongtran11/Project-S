using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(Collider2D))]
public class DamageEffect : MonoBehaviour
{
    [SerializeField] private Color _effectColor;
    [SerializeField] private float _effectDuration;
    [SerializeField] LayerMask _hitLayer;
    private SpriteRenderer _spriteRenderer;
    private Coroutine _flashingCoroutine;
    void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.GetComponent<AttackHit>())
        {
            return;
        }

        if (_flashingCoroutine != null)
        {
            StopCoroutine(_flashingCoroutine);
            _flashingCoroutine = null;
        }
        _flashingCoroutine = StartCoroutine(OnDamage());
    }
    public IEnumerator OnDamage()
    {
        _spriteRenderer.color = _effectColor;
        yield return new WaitForSeconds(_effectDuration);
        _spriteRenderer.color = Color.white;
        yield return new WaitForSeconds(_effectDuration);
        _spriteRenderer.color = _effectColor;
        yield return new WaitForSeconds(_effectDuration);
        _spriteRenderer.color = Color.white;
    }
}
