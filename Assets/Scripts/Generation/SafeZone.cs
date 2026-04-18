using UnityEngine;
using System.Collections;
using Labirint.Core;

namespace Labirint.Generation
{
    public class SafeZone : MonoBehaviour
    {
        private bool isFinished = false;

        private void OnTriggerEnter(Collider other)
        {
            if (isFinished) return;

            // ЛОГ В КОНСОЛЬ: Поможет нам понять, О ЧЕМ думает Unity
            Debug.Log("<color=cyan>SafeZone: Касание от объекта " + other.name + " (Tag: " + other.tag + ")</color>");

            // Глобальная проверка: тег, имя или наличие скрипта игрока
            bool isPlayer = other.CompareTag("Player") || 
                           other.name.Contains("Standart") || 
                           other.name.Contains("Scout") ||
                           other.GetComponentInParent<Labirint.Player.PlayerController>() != null;

            if (isPlayer)
            {
                isFinished = true;
                Debug.Log("<color=green>!!! ПОБЕДА ЗАСЧИТАНА !!!</color>");
                StartCoroutine(WinSequence());
            }
        }

        private IEnumerator WinSequence()
        {
            // 1. Возвращаем прежнюю задержку (1 секунда), чтобы игрок успел зайти глубоко в зону
            yield return new WaitForSeconds(1.0f);

            // 2. Создаем защитные стены (эффект кустов)
            SpawnProtectionWalls();
            
            // 3. УМЕНЬШАЕМ задержку перед выходом в меню (теперь почти сразу)
            yield return new WaitForSeconds(0.5f);
            
            // 4. Выход в меню
            if (GameManager.Instance != null)
                GameManager.Instance.BackToMenu();
            else
                UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
        }

        private void SpawnProtectionWalls()
        {
            Vector3 center = transform.position;
            float size = 1.0f; 

            CreateWall(new Vector3(center.x + size, center.y + 1, center.z), new Vector3(0.1f, 2f, size * 2));
            CreateWall(new Vector3(center.x - size, center.y + 1, center.z), new Vector3(0.1f, 2f, size * 2));
            CreateWall(new Vector3(center.x, center.y + 1, center.z + size), new Vector3(size * 2, 2f, 0.1f));
            CreateWall(new Vector3(center.x, center.y + 1, center.z - size), new Vector3(size * 2, 2f, 0.1f));
        }

        private void CreateWall(Vector3 pos, Vector3 scale)
        {
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.transform.position = pos;
            wall.transform.localScale = scale;
            
            var obstacle = wall.AddComponent<UnityEngine.AI.NavMeshObstacle>();
            obstacle.carving = true;

            var renderer = wall.GetComponent<Renderer>();
            if (renderer != null) renderer.material.color = new Color(0.1f, 0.5f, 0.1f);
        }
    }
}
