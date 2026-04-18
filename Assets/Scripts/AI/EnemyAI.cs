using UnityEngine;
using UnityEngine.AI;
using Labirint.Core;
using Labirint.Player;
using Labirint.Camera;
using System.Collections;

namespace Labirint.AI
{
    public class EnemyAI : Character
    {
        public float damageToPlayer = 34f; 
        
        [Header("AI Speed Settings")]
        [SerializeField] private float baseSpeed = 3.5f;
        [SerializeField] private float maxSpeed = 7f;
        [SerializeField] private float accelerationOverTime = 0.1f; 
        [SerializeField] private float proximityBoostRange = 5f; 
        [SerializeField] private float proximityBoostMultiplier = 1.5f; 
        
        private NavMeshAgent agent;
        private Transform target;
        private float currentTargetSpeed;
        private bool isStunned = false;

        [Header("AI Effects & Sound")]
        public ParticleSystem dustVFX;
        public AudioClip attackSFX;
        public AudioClip growlSFX;
        private AudioSource spatialAudio;

        protected override void Start()
        {
            base.Start();
            currentTargetSpeed = baseSpeed;
            agent = GetComponent<NavMeshAgent>();
            
            // Настройка пространственного звука
            spatialAudio = gameObject.AddComponent<AudioSource>();
            spatialAudio.clip = growlSFX;
            spatialAudio.loop = true;
            spatialAudio.spatialBlend = 1.0f; // 3D Sound
            spatialAudio.minDistance = 2f;
            spatialAudio.maxDistance = 15f;
            spatialAudio.rolloffMode = AudioRolloffMode.Logarithmic;
            if (growlSFX != null) spatialAudio.Play();

            if (agent != null) 
            {
                agent.speed = baseSpeed;
                agent.stoppingDistance = 1.2f;
                agent.acceleration = 12f;
            }

            if (agent != null)
            {
                NavMeshHit hit;
                if (NavMesh.SamplePosition(transform.position, out hit, 10f, NavMesh.AllAreas)) agent.Warp(hit.position);
            }
            
            FindBestTarget();
        }

        private void FindBestTarget()
        {
            GameObject[] potentialTargets = GameObject.FindGameObjectsWithTag("Player");
            float closestDistance = Mathf.Infinity;
            GameObject closest = null;

            foreach (GameObject obj in potentialTargets)
            {
                float dist = Vector3.Distance(transform.position, obj.transform.position);
                if (dist < closestDistance)
                {
                    closestDistance = dist;
                    closest = obj;
                }
            }

            if (closest != null) target = closest.transform;
        }

        private float targetCheckTimer = 0f;

        void Update()
        {
            if (isDead) return;

            // Синхронизация с аниматором
            if (animator != null && agent != null)
            {
                animator.SetFloat("Speed", agent.velocity.magnitude);
            }

            // Динамическая настройка звука (рычание становится выше при ускорении)
            if (spatialAudio != null && agent != null)
            {
                spatialAudio.pitch = 0.8f + (agent.velocity.magnitude / maxSpeed) * 0.4f;
            }

            // Эффект пыли при беге
            if (dustVFX != null)
            {
                if (agent.velocity.magnitude > 0.5f && !dustVFX.isPlaying) dustVFX.Play();
                else if (agent.velocity.magnitude <= 0.5f && dustVFX.isPlaying) dustVFX.Stop();
            }

            // Каждые 0.5 сек проверяем наличие более близкой цели (например, приманки)
            targetCheckTimer += Time.deltaTime;
            if (targetCheckTimer > 0.5f)
            {
                targetCheckTimer = 0f;
                FindBestTarget();
            }

            if (target != null && agent != null && agent.isActiveAndEnabled && !isDead && !isStunned)
            {
                if (!agent.isOnNavMesh) { WarpBack(); return; }

                if (currentTargetSpeed < maxSpeed) currentTargetSpeed += accelerationOverTime * Time.deltaTime;
                
                float distance = Vector3.Distance(transform.position, target.position);
                agent.speed = (distance < proximityBoostRange) ? currentTargetSpeed * proximityBoostMultiplier : currentTargetSpeed;
                
                agent.SetDestination(target.position);
            }
        }

        private void WarpBack()
        {
            NavMeshHit hit;
            if (NavMesh.SamplePosition(transform.position, out hit, 5f, NavMesh.AllAreas)) agent.Warp(hit.position);
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (isDead || isStunned) return;
            
            // Проверяем попадание по игроку или приманке
            if (collision.gameObject.CompareTag("Player"))
            {
                if (animator != null) animator.SetTrigger("Attack");
                if (audioSource != null && attackSFX != null) audioSource.PlayOneShot(attackSFX);

                if (collision.gameObject.TryGetComponent<PlayerController>(out var player))
                {
                    player.TakeDamage(damageToPlayer);
                    StartCoroutine(RetreatAndStun());
                }
                else if (collision.gameObject.name.Contains("Decoy"))
                {
                    // Если ударила приманку - просто замирает (эффект замешательства)
                    StartCoroutine(RetreatAndStun());
                }
            }
        }

        private IEnumerator RetreatAndStun()
        {
            isStunned = true;
            if (agent.isActiveAndEnabled && agent.isOnNavMesh) 
            {
                agent.isStopped = true;
                agent.ResetPath();
            }

            if (animator != null) animator.SetBool("IsStunned", true);

            if (target != null)
            {
                Vector3 backwardDir = (transform.position - target.position).normalized;
                float elapsed = 0f;
                float duration = 0.5f;
                Vector3 startPos = transform.position;
                Vector3 endPos = transform.position + backwardDir * 1.0f;

                while (elapsed < duration)
                {
                    elapsed += Time.deltaTime;
                    transform.position = Vector3.Lerp(startPos, endPos, elapsed / duration);
                    yield return null;
                }
            }

            yield return new WaitForSeconds(1.0f);
            if (!isDead && agent.isActiveAndEnabled && agent.isOnNavMesh) agent.isStopped = false;
            if (animator != null) animator.SetBool("IsStunned", false);
            isStunned = false;
        }

        public void ApplyStun(float duration) { StartCoroutine(SimpleStun(duration)); }
        private IEnumerator SimpleStun(float duration)
        {
            isStunned = true;
            if (agent.isActiveAndEnabled && agent.isOnNavMesh) agent.isStopped = true;
            yield return new WaitForSeconds(duration);
            if (!isDead && agent.isActiveAndEnabled && agent.isOnNavMesh) agent.isStopped = false;
            isStunned = false;
        }
    }
}