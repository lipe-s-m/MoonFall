using UnityEngine;

namespace AstronautPlayer
{
	public class AstronautPlayer : MonoBehaviour
	{
		private Animator anim;
		private CharacterController controller;

		[Header("Configurações 2.5D")]
		public float speed = 6.0f;
		public float gravity = 20.0f;
		public float jumpForce = 8.0f;
		public float forcaDeEmpurrao = 4.0f;
        
        [Tooltip("Velocidade extra aplicada para baixo no Fast Fall")]
        public float fastFallForce = 15.0f; // <--- NOVA VARIÁVEL AQUI

		private Vector3 velocity;
		private float horizontalInput;
		private float groundedTimer;

		// Variável que vai gravar a "linha" do trilho 2.5D
		private float posicaoZInicial;

		void Start()
		{
			controller = GetComponent<CharacterController>();
			anim = gameObject.GetComponentInChildren<Animator>();

			// Grava o Z exato onde o Cooper nasceu no cenário
			posicaoZInicial = transform.position.z;
		}

		void Update()
		{
			// 1. Lê o teclado
			horizontalInput = Input.GetAxisRaw("Horizontal");

			// 2. Buffer de Chão (Coyote Time)
			if (controller.isGrounded)
			{
				groundedTimer = 0.2f;
			}
			else
			{
				groundedTimer -= Time.deltaTime;
			}

			// ==========================================
			// 3. ESTADO: CHÃO (Física + Animação)
			// ==========================================
			if (groundedTimer > 0f)
			{
				// --- FÍSICA ---
				// Estabiliza a gravidade para o sensor não falhar
				if (velocity.y < 0)
				{
					velocity.y = -2f;
				}

				// O PULO: Se apertar espaço, injeta força e zera o timer
				if (Input.GetKeyDown(KeyCode.Space))
				{
					velocity.y = jumpForce;
					groundedTimer = 0f;
				}

				// --- ANIMAÇÃO ---
				// Garante que a pose congelada está desligada
				anim.SetBool("IsJumping", false);

				// Roda a animação de andar/parar
				if (Mathf.Abs(horizontalInput) > 0)
				{
					anim.SetInteger("AnimationPar", 1);
				}
				else
				{
					anim.SetInteger("AnimationPar", 0);
				}
			}
			// ==========================================
			// 4. ESTADO: AR (Animação + Fast Fall)
			// ==========================================
			else
			{
				// Liga o gatilho da pose congelada do pulo
				anim.SetBool("IsJumping", true);

                // --- NOVA MECÂNICA: FAST FALL ---
                // Se apertar 'S' enquanto estiver no ar
                if (Input.GetKeyDown(KeyCode.S))
                {
                    // Força a velocidade vertical instantaneamente para baixo
                    velocity.y = -fastFallForce; 
                }
			}

			// 5. Aplica a Gravidade e Move
			velocity.y -= gravity * Time.deltaTime;
			Vector3 finalMovement = new Vector3(horizontalInput * speed, velocity.y, 0f);
			controller.Move(finalMovement * Time.deltaTime);
		}

		void LateUpdate()
		{
			// 6. Gira o personagem corretamente (Frente/Costas)
			if (horizontalInput > 0)
			{
				transform.eulerAngles = new Vector3(0f, 90f, 0f);
			}
			else if (horizontalInput < 0)
			{
				transform.eulerAngles = new Vector3(0f, -90f, 0f);
			}

			// 7. O CADEADO DO EIXO Z (Trava 2.5D)
			Vector3 posicaoTravada = transform.position;
			posicaoTravada.z = posicaoZInicial;
			transform.position = posicaoTravada;
		}

		// 8. FÍSICA DE EMPURRAR BLOCOS
		void OnControllerColliderHit(ControllerColliderHit hit)
		{
			Rigidbody body = hit.collider.attachedRigidbody;

			if (body == null || body.isKinematic)
			{
				return;
			}

			if (hit.moveDirection.y < -0.3f)
			{
				return;
			}

			Vector3 pushDir = new Vector3(hit.moveDirection.x, 0, 0);
			body.velocity = pushDir * forcaDeEmpurrao;
		}
	}
}