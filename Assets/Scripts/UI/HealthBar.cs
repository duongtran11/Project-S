using UnityEngine;
using UnityEngine.UI;

namespace App.Runtime.UI
{
    public class HealthBar : MonoBehaviour
    {
        [SerializeField]
        private Slider _healthBarSlider;
        private IDamageable _damageableAgent;

        public void SetupHealthBar(float maxHealth)
        {
            _healthBarSlider.maxValue = maxHealth;
        }

        public void Initialize(IDamageable damageableAgent)
        {
            _damageableAgent = damageableAgent;
            _healthBarSlider.maxValue = damageableAgent.MaxHealth;
            _healthBarSlider.minValue = 0f;
            _healthBarSlider.value = damageableAgent.CurrentHealth;
            _damageableAgent.OnHealthChanged += UpdateHealthBar;
        }

        public void Deinitialize()
        {
            _damageableAgent.OnHealthChanged -= UpdateHealthBar;
        }

        private void UpdateHealthBar(float value)
        {
            if (_healthBarSlider.value >= 0f && _healthBarSlider.value <= _healthBarSlider.maxValue)
            {
                _healthBarSlider.value -= value;
            }
        }
    }
}
