using UnityEngine;
using Labirint.Core;

namespace Labirint.UI
{
    /// <summary>
    /// Управляет выбором персонажа в отдельной сцене.
    /// </summary>
    public class CharacterSelectionManager : MonoBehaviour
    {
        private void Start()
        {
            // Проверка: если в сцене нет EventSystem, кнопки не будут работать
            if (FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                Debug.LogError("<color=red>ВНИМАНИЕ: В сцене CharacterSelection отсутствует EventSystem! Создайте её через UI -> Event System.</color>");
            }
        }

        public void SelectCharacter(int index)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.selectedCharacterIndex = index;
                Debug.Log("Character Switched to: " + GameManager.Instance.GetSelectedCharacterName());
            }
        }

        public void OnClickBackToMenu()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.BackToMenu();
            }
        }
    }
}
