using UnityEngine;
using UnityEngine.UI;
using TMPro; // Добавляем поддержку современного текста
using Labirint.Core;

namespace Labirint.UI
{
    /// <summary>
    /// Управляет главным меню и позволяет настраивать параметры игры.
    /// </summary>
    public class MenuManager : MonoBehaviour
    {
        [Header("Settings UI (TextMeshPro)")]
        public TMP_InputField widthInput;
        public TMP_InputField lengthInput;
        public TMP_Text selectedCharacterText; // Поле для надписи под названием игры

        void Start()
        {
            // ПРИНУДИТЕЛЬНО ОСВОБОЖДАЕМ МЫШКУ (Важно для режима от 1-го лица)
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            // Синхронизируем индекс с GameManager
            if (GameManager.Instance != null)
            {
                currentCharacterIndex = GameManager.Instance.selectedCharacterIndex;
            }
            
            UpdateSelectedCharacterDisplay();
        }

        public void UpdateSelectedCharacterDisplay()
        {
            if (selectedCharacterText != null && GameManager.Instance != null)
            {
                selectedCharacterText.text = GameManager.Instance.GetSelectedCharacterName();
            }
        }

        public void OnClickGoToSelection()
        {
            if (GameManager.Instance != null) GameManager.Instance.GoToCharacterSelection();
        }

        private int currentCharacterIndex = 0;

        public void SelectCharacter(int index)
        {
            currentCharacterIndex = index;
            Debug.Log("Selected Character Index: " + index);
        }

        public void OnClickPlay()
        {
            int w = 15;
            int l = 15;

            if (widthInput != null && int.TryParse(widthInput.text, out int resW)) w = resW;
            if (lengthInput != null && int.TryParse(lengthInput.text, out int resL)) l = resL;

            // Передаем данные через GameManager (теперь с индексом персонажа)
            if (GameManager.Instance != null)
            {
                GameManager.Instance.StartGame(w, l, currentCharacterIndex);
            }
        }

        public void OnClickExit()
        {
            Application.Quit();
            Debug.Log("Game Exited");
        }

        public void SetCameraMode(int mode)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.cameraMode = mode;
                Debug.Log("<color=orange>[CAMERA] Mode set to: " + (mode == 1 ? "FIRST Person" : "THIRD Person") + "</color>");
            }
            else
            {
                Debug.LogError("MenuManager: GameManager NOT FOUND!");
            }
        }
    }
}
