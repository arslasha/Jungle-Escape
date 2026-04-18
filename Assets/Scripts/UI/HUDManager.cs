using UnityEngine;
using UnityEngine.UI;
using Labirint.Core;

namespace Labirint.UI
{
    /// <summary>
    /// Управляет игровым интерфейсом (HUD) в реальном времени.
    /// </summary>
    public class HUDManager : MonoBehaviour
    {
        [Header("UI References")]
        public Slider healthBar;
        public Text statusText; // "Find the Safe Zone!"

        private Character player;

        void Start()
        {
            // Ищем игрока в сцене
            var playerObj = Object.FindFirstObjectByType<Labirint.Player.PlayerController>();
            if (playerObj != null)
            {
                player = playerObj;
                // Подписываемся на событие изменения здоровья
                player.OnHealthChanged += UpdateHealthBar;
                
                // Мгновенно обновляем HUD в начале игры
                UpdateHealthBar(player.CurrentHealth, player.MaxHealth);
            }
        }

        private void OnDestroy()
        {
            // Отписываемся при уничтожении, чтобы избежать утечек памяти
            if (player != null)
            {
                player.OnHealthChanged -= UpdateHealthBar;
            }
        }

        public void UpdateHealthBar(float current, float max)
        {
            if (healthBar != null)
            {
                healthBar.maxValue = max;
                healthBar.value = current;
            }
        }

        public void SetStatusText(string text)
        {
            if (statusText != null) statusText.text = text;
        }
    }
}
