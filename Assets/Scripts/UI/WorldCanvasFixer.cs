using UnityEngine;
using UnityEngine.UI;

namespace Labirint.UI
{
    [ExecuteInEditMode]
    public class WorldCanvasFixer : MonoBehaviour
    {
        public float heightOffset = 2.0f;
        public float worldScale = 0.005f;

        void Update()
        {
            Canvas canvas = GetComponent<Canvas>();
            if (canvas != null)
            {
                // Форсируем режим мирового пространства
                canvas.renderMode = RenderMode.WorldSpace;
            }

            // Настраиваем размер и позицию через RectTransform
            RectTransform rect = GetComponent<RectTransform>();
            if (rect != null)
            {
                // Устанавливаем масштаб (делаем Canvas маленьким для мирового пространства)
                rect.localScale = new Vector3(worldScale, worldScale, worldScale);
                
                // Центрируем над родителем
                rect.localPosition = new Vector3(0, heightOffset, 0);
            }

            // Добавляем эффект поворота к камере (Billboard)
            if (UnityEngine.Camera.main != null)
            {
                transform.LookAt(transform.position + UnityEngine.Camera.main.transform.forward);
            }
        }
    }
}
