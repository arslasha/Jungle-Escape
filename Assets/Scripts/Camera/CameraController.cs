using UnityEngine;
using Labirint.Core;

namespace Labirint.Camera
{
    public class CameraController : MonoBehaviour
    {
        public Transform target; 
        
        [Header("Third Person Settings")]
        public Vector3 offset3rd = new Vector3(0f, 10f, -5f);
        
        [Header("First Person Settings")]
        public Vector3 offset1st = new Vector3(0f, 0.8f, 0.2f);
        public float mouseSensitivity = 300f; // Увеличено для более резкого управления
        
        private float xRotation = 0f;
        private int currentMode = 0;

        void Start()
        {
            if (GameManager.Instance != null)
                currentMode = GameManager.Instance.cameraMode;

            // Блокируем курсор в центре экрана для 1-го лица
            if (currentMode == 1)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        void LateUpdate()
        {
            if (target == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null) target = player.transform;
                else return;
            }

            if (currentMode == 1) // --- FIRST PERSON ---
            {
                // Читаем ввод мыши
                float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
                float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

                // Вращаем тело персонажа ВЛЕВО-ВПРАВО
                target.Rotate(Vector3.up * mouseX);

                // Вращаем голову (камеру) ВВЕРХ-ВНИЗ
                xRotation -= mouseY;
                xRotation = Mathf.Clamp(xRotation, -90f, 90f); // Чтобы не сломать шею

                transform.position = target.position + target.rotation * offset1st;
                transform.rotation = target.rotation * Quaternion.Euler(xRotation, 0f, 0f);
            }
            else // --- THIRD PERSON ---
            {
                transform.position = target.position + offset3rd;
                transform.LookAt(target); 
                
                // Освобождаем мышь
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }
    }
}