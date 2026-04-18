using UnityEngine;

namespace Labirint.UI
{
    /// <summary>
    /// Поворачивает UI-элемент к камере, чтобы полоска здоровья над головой всегда была видна игроку.
    /// </summary>
    public class FloatingHealthBar : MonoBehaviour
    {
        private Transform mainCamera;

        void Start()
        {
            // Находим главную камеру в начале игры
            if (UnityEngine.Camera.main != null)
            {
                mainCamera = UnityEngine.Camera.main.transform;
            }
        }

        // LateUpdate используется для камер, чтобы поворот происходил после того, как камера переместилась
        void LateUpdate()
        {
            if (mainCamera != null)
            {
                // Поворачиваем объект так, чтобы он смотрел на камеру
                transform.LookAt(transform.position + mainCamera.forward);
            }
        }
    }
}
