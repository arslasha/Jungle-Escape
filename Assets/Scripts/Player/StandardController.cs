using UnityEngine;
using System.Collections;

namespace Labirint.Player
{
    public class StandardController : PlayerController
    {
        [Header("Standard Abilities")]
        public float dashPower = 15f;
        public float dashTime = 0.2f;

        private bool isDashing = false;

        protected override bool UseBasicAbility()
        {
            StartCoroutine(PerformDash());
            return true;
        }

        protected override bool UseUltimateAbility()
        {
            var enemy = Object.FindAnyObjectByType<Labirint.AI.EnemyAI>();
            if (enemy != null)
            {
                enemy.ApplyStun(2.5f);
                return true;
            }
            return false;
        }

        private IEnumerator PerformDash()
        {
            isDashing = true;
            yield return new WaitForSeconds(dashTime);
            isDashing = false;
        }

        protected override void Move()
        {
            if (rb == null) return;
            float curSpeed = isDashing ? dashPower : speed;
            Vector3 movement = new Vector3(inputVector.x, 0, inputVector.y).normalized * curSpeed;
            movement.y = rb.linearVelocity.y;
            rb.linearVelocity = movement;
        }
    }
}
