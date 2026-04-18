using UnityEngine;

namespace Labirint.Core
{
    // АБСТРАКЦИЯ: Это базовый класс. Он задает общие правила для игрока и врагов.
    public abstract class Character : MonoBehaviour
    {
        // ИНКАПСУЛЯЦИЯ: Прячем здоровье от других скриптов (protected значит, 
        // что доступ есть только у этого класса и его наследников)
        [SerializeField] protected float maxHealth = 100f;
        protected float currentHealth;
        protected bool isDead = false;

        // Свойства для доступа извне (Интерфейса)
        public float MaxHealth => maxHealth;
        public float CurrentHealth => currentHealth;

        public System.Action<float, float> OnHealthChanged; // Событие: (текущее_ХП, макс_ХП)

        [Header("Effects & Animation")]
        public Animator animator;
        public AudioSource audioSource;
        public ParticleSystem hitVFX;
        public ParticleSystem deathVFX;

        [Header("Audio Clips")]
        public AudioClip hitSound;
        public AudioClip deathSound;

        [Header("UI Reference")]
        public UnityEngine.UI.Slider worldHealthSlider;

        // virtual означает, что наследники смогут дополнить этот метод
        protected virtual void Start()
        {
            currentHealth = maxHealth;
            
            // Автоматический поиск компонентов, если они не заданы
            if (animator == null) animator = GetComponentInChildren<Animator>();
            if (audioSource == null) audioSource = GetComponent<AudioSource>();
            
            // Если слайдер не назначен в инспекторе, пробуем найти его в дочерних объектах
            if (worldHealthSlider == null) worldHealthSlider = GetComponentInChildren<UnityEngine.UI.Slider>();
            
            UpdateWorldBar();
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        // ПОЛИМОРФИЗМ: Виртуальный метод получения урона. 
        public virtual void TakeDamage(float damage)
        {
            if (isDead) return;

            currentHealth -= damage;
            UpdateWorldBar(); 
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
            
            // Визуальные и звуковые эффекты урона
            if (hitVFX != null) hitVFX.Play();
            if (audioSource != null && hitSound != null) audioSource.PlayOneShot(hitSound);
            if (animator != null) animator.SetTrigger("Hit");

            Debug.Log($"[CHARACTER] {gameObject.name} получил урон: {damage}. ХП: {currentHealth}");

            if (currentHealth <= 0) Die();
        }

        private void UpdateWorldBar()
        {
            if (worldHealthSlider != null)
            {
                worldHealthSlider.maxValue = maxHealth;
                worldHealthSlider.value = currentHealth;
            }
        }

        // ПОЛИМОРФИЗМ: Базовая логика смерти 
        protected virtual void Die()
        {
            if (isDead) return;
            isDead = true;

            // Эффекты смерти
            if (deathVFX != null) 
            {
                deathVFX.transform.SetParent(null); // Открепляем, чтобы частицы доиграли
                deathVFX.Play();
                Destroy(deathVFX.gameObject, 2f);
            }
            if (audioSource != null && deathSound != null) 
            {
                // Проигрываем звук в мировой позиции, так как объект будет удален
                AudioSource.PlayClipAtPoint(deathSound, transform.position);
            }
            
            if (animator != null) animator.SetTrigger("Die");

            // Задержка перед удалением, если есть анимация (в данном случае просто удаляем)
            Destroy(gameObject, 0.1f);
        }
    }
}