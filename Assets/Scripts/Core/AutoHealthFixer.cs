using UnityEngine;
using Labirint.AI;

namespace Labirint.Core
{
    public class AutoHealthFixer : MonoBehaviour
    {
        void Update()
        {
            // 1. Постоянно ищем всех врагов в сцене и "срезаем" им урон
            EnemyAI[] enemies = Object.FindObjectsByType<EnemyAI>(FindObjectsSortMode.None);
            foreach (var enemy in enemies)
            {
                if (enemy.damageToPlayer > 34f)
                {
                    enemy.damageToPlayer = 34f;
                    Debug.Log("AutoFixer: Враг " + enemy.name + " усмирен! Урон снижен до 34.");
                }
            }

            // 2. Убеждаемся, что игрок имеет 100 ХП и он жив
            // (Текущее здоровье может меняться, но нам важно, чтобы оно не было равно 0 в начале)
        }
    }
}
