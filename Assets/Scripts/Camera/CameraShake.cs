using UnityEngine;
using System.Collections;

namespace Labirint.Camera
{
    public class CameraShake : MonoBehaviour
    {
        private Vector3 originalPos;

        public void Shake(float duration, float magnitude)
        {
            StopAllCoroutines();
            StartCoroutine(PerformShake(duration, magnitude));
        }

        private IEnumerator PerformShake(float duration, float magnitude)
        {
            originalPos = transform.localPosition;
            float elapsed = 0.0f;

            while (elapsed < duration)
            {
                float x = Random.Range(-1f, 1f) * magnitude;
                float y = Random.Range(-1f, 1f) * magnitude;

                transform.localPosition = originalPos + new Vector3(x, y, 0);

                elapsed += Time.deltaTime;
                yield return null;
            }

            transform.localPosition = originalPos;
        }
    }
}
