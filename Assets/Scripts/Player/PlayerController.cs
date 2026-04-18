using UnityEngine;
using UnityEngine.SceneManagement;
using Labirint.Core;

namespace Labirint.Player
{
    public class PlayerController : Character 
    {
        [Header("Movement")]
        public float speed = 5f; 
        
        [Header("Ability Cooldowns")]
        public float basicAbilityCD = 3f;
        public float ultimateAbilityCD = 15f;

        protected Rigidbody rb;
        protected Vector2 inputVector;
        
        private float lastBasicTime = -100f;
        private float lastUltTime = -100f;

        [Header("Procedural Animation (Head Bob)")]
        public Transform cameraTransform;
        public float bobFrequency = 5f;
        public float bobAmount = 0.05f;
        private float bobTimer = 0f;
        private Vector3 defaultCameraPos;

        protected override void Start()
        {
            base.Start();
            
            if (cameraTransform == null) cameraTransform = GetComponentInChildren<UnityEngine.Camera>()?.transform;
            if (cameraTransform != null) defaultCameraPos = cameraTransform.localPosition;

            rb = GetComponent<Rigidbody>();
            if (rb != null) 
            {
                rb.freezeRotation = true;
                rb.useGravity = true;
                rb.mass = 1000f; // Делаем игрока тяжелым, чтобы горилла не могла им "играть в футбол"
                rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic; 
            }
        }

        protected virtual void Update()
        {
            if (isDead) return;

            inputVector.x = Input.GetAxisRaw("Horizontal"); 
            inputVector.y = Input.GetAxisRaw("Vertical");   

            // Обновляем параметры аниматора
            if (animator != null)
            {
                float horizontalSpeed = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z).magnitude;
                animator.SetFloat("Speed", horizontalSpeed);
            }

            HandleHeadBob();

            if (Input.GetKeyDown(KeyCode.Space) && Time.time >= lastBasicTime + basicAbilityCD)
            {
                if (UseBasicAbility()) 
                {
                    lastBasicTime = Time.time;
                    if (animator != null) animator.SetTrigger("AbilityBasic");
                }
            }

            if (Input.GetKeyDown(KeyCode.Q) && Time.time >= lastUltTime + ultimateAbilityCD)
            {
                if (UseUltimateAbility()) 
                {
                    lastUltTime = Time.time;
                    if (animator != null) animator.SetTrigger("AbilityUlt");
                }
            }
        }

        private void HandleHeadBob()
        {
            if (cameraTransform == null || rb == null) return;

            // Процедурная анимация покачивания головы при ходьбе
            if (inputVector.magnitude > 0.1f)
            {
                bobTimer += Time.deltaTime * bobFrequency;
                cameraTransform.localPosition = new Vector3(
                    defaultCameraPos.x,
                    defaultCameraPos.y + Mathf.Sin(bobTimer) * bobAmount,
                    defaultCameraPos.z
                );
            }
            else
            {
                bobTimer = 0;
                cameraTransform.localPosition = Vector3.Lerp(cameraTransform.localPosition, defaultCameraPos, Time.deltaTime * 5f);
            }
        }

        protected virtual void FixedUpdate()
        {
            if (isDead || rb == null) return;
            Move();
        }

        protected virtual void Move()
        {
            Vector3 movement;
            
            // Если мы в режиме от 1-го лица, двигаемся относительно взгляда
            if (GameManager.Instance != null && GameManager.Instance.cameraMode == 1)
            {
                movement = (transform.forward * inputVector.y + transform.right * inputVector.x).normalized * speed;
            }
            else // 3-е лицо (вид сверху) - двигаемся по глобальным осям
            {
                movement = new Vector3(inputVector.x, 0, inputVector.y).normalized * speed;
            }

            movement.y = rb.linearVelocity.y;
            rb.linearVelocity = movement;
        }

        protected virtual bool UseBasicAbility() { return false; }
        protected virtual bool UseUltimateAbility() { return false; }

        protected override void Die()
        {
            if (isDead) return;
            base.Die();
            Debug.Log("Game Over. Restarting...");
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}