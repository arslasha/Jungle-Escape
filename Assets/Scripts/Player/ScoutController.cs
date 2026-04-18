using UnityEngine;
using System.Collections;
using Labirint.AI;

namespace Labirint.Player
{
    public class ScoutController : PlayerController
    {
        [Header("Scout Abilities")]
        public float speedBoostMultiplier = 2f;
        public float boostDuration = 3f;

        [Header("Scout FX")]
        public ParticleSystem speedTrailVFX;
        public AudioClip boostSFX;
        public AudioClip decoySFX;
        public GameObject smokePoofPrefab;

        private bool isBoosting = false;

        protected override bool UseBasicAbility()
        {
            if (isBoosting) return false;
            StartCoroutine(BoostRoutine());
            return true;
        }

        private IEnumerator BoostRoutine()
        {
            isBoosting = true;
            if (speedTrailVFX != null) speedTrailVFX.Play();
            if (audioSource != null && boostSFX != null) audioSource.PlayOneShot(boostSFX);

            float originalSpeed = speed;
            speed *= speedBoostMultiplier;
            Debug.Log("<color=cyan>[PLAYER]</color> Scout: Speed Boost Active!");

            yield return new WaitForSeconds(boostDuration);

            speed = originalSpeed;
            if (speedTrailVFX != null) speedTrailVFX.Stop();
            isBoosting = false;
            Debug.Log("<color=cyan>[PLAYER]</color> Scout: Speed Boost Ended.");
        }

        protected override bool UseUltimateAbility()
        {
            // УЛЬТА: Создание голограммы-приманки
            SpawnDecoy();
            return true;
        }

        private void SpawnDecoy()
        {
            Debug.Log("<color=magenta>[PLAYER]</color> Scout ULTIMATE: Decoy Deployed!");
            
            if (audioSource != null && decoySFX != null) audioSource.PlayOneShot(decoySFX);

            // 1. Создаем копию игрока (просто капсула того же цвета)
            GameObject decoy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            decoy.name = "ScoutDecoy";
            decoy.transform.position = transform.position + transform.forward * 1.5f;
            decoy.tag = "Player"; // ГЛАВНЫЙ ХАК: Горилла ищет по тегу Player

            // Эффект появления
            if (smokePoofPrefab != null) Instantiate(smokePoofPrefab, decoy.transform.position, Quaternion.identity);

            // 2. Делаем ее проходимой
            var col = decoy.GetComponent<Collider>();
            if (col != null) col.isTrigger = true;

            // 3. Делаем ее похожей на голограмму (полупрозрачный синий)
            var renderer = decoy.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = new Color(0, 0.8f, 1f, 0.5f);
                // Включаем прозрачность
                renderer.material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                renderer.material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                renderer.material.SetInt("_ZWrite", 0);
                renderer.material.DisableKeyword("_ALPHATEST_ON");
                renderer.material.EnableKeyword("_ALPHABLEND_ON");
                renderer.material.renderQueue = 3000;
            }

            // 3. Уничтожаем приманку через 6 секунд
            Destroy(decoy, 6f);
        }
    }
}
