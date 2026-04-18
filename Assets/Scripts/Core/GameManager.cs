using UnityEngine;
using UnityEngine.SceneManagement;

namespace Labirint.Core
{
    /// <summary>
    /// Глобальный менеджер игры для управления сценами и передачи данных.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Game Settings")]
        public int mazeWidth = 15;
        public int mazeLength = 15;
        public int selectedCharacterIndex = 0; // 0 - Стандарт, 1 - Скаут
        public int cameraMode = 0; // 0 - 3-е лицо (сверху), 1 - 1-е лицо
        public float enemySpeedMultiplier = 1f;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                transform.SetParent(null); // Принудительно выходим из-под родителя
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void StartGame(int width, int length, int characterIndex)
        {
            mazeWidth = width;
            mazeLength = length;
            selectedCharacterIndex = characterIndex;
            SceneManager.LoadScene("GameScene");
        }

        public void RestartGame()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void BackToMenu()
        {
            SceneManager.LoadScene("MainMenu");
        }

        public void GoToCharacterSelection()
        {
            SceneManager.LoadScene("CharacterSelection");
        }

        public string GetSelectedCharacterName()
        {
            switch (selectedCharacterIndex)
            {
                case 1: return "Scout";
                case 2: return "Guardian"; // На будущее
                default: return "Standart";
            }
        }
    }
}
