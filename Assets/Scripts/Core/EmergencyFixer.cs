using UnityEngine;
using UnityEngine.UI;
using Labirint.Core;
using Labirint.AI;
using Labirint.Player;
using Labirint.UI;

namespace Labirint.Core
{
    public class EmergencyFixer : MonoBehaviour
    {
        void Start()
        {
            InvokeRepeating("SuperFix", 0.1f, 1.0f); // Повторяем починку каждую секунду для верности
        }

        void SuperFix()
        {
            // 1. Ищем плеер
            PlayerController player = Object.FindFirstObjectByType<PlayerController>();
            if (player == null) { Debug.LogWarning("Fixer: Не нашел Игрока!"); return; }

            // 2. Ищем Canvas полоски ХП
            Canvas canvas = Object.FindFirstObjectByType<Canvas>();
            if (canvas != null)
            {
                // Привязываем к игроку, если еще не привязан
                if (canvas.transform.parent != player.transform)
                {
                    canvas.transform.SetParent(player.transform);
                    Debug.Log("Fixer: Canvas привязан к Игроку.");
                }

                // Настраиваем режим и позицию
                canvas.renderMode = RenderMode.WorldSpace;
                canvas.transform.localScale = new Vector3(0.005f, 0.005f, 0.005f);
                canvas.transform.localPosition = new Vector3(0, 2.5f, 0);

                // Добавляем Billboard если его нет
                if (canvas.gameObject.GetComponent<FloatingHealthBar>() == null)
                    canvas.gameObject.AddComponent<FloatingHealthBar>();
            }

            // 3. Исправляем урон всем врагам
            EnemyAI[] enemies = Object.FindObjectsByType<EnemyAI>(FindObjectsSortMode.None);
            foreach (var enemy in enemies)
            {
                enemy.damageToPlayer = 34f;
            }

            // 4. Проверяем HUDManager
            HUDManager hud = Object.FindFirstObjectByType<HUDManager>();
            if (hud != null && hud.healthBar == null)
            {
                hud.healthBar = Object.FindFirstObjectByType<Slider>();
            }
        }
    }
}
