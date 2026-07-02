using UnityEngine;

namespace AstronautPlayer
{
	public class AstronautPlayerArena : MonoBehaviour
	{
		private Animator anim;
		private CharacterController controller;

		[Header("Configurações 2.5D (Arena)")]
		public float walkSpeed = 6.0f;
		public float sprintSpeed = 10.0f; // Velocidade correndo (Shift)
		public float gravity = 20.0f;
		public float jumpForce = 8.0f;
		public float forcaDeEmpurrao = 4.0f;

		[Header("Pulos Especiais (Arena)")]
		public int maxJumps = 2; // Pulo Duplo
		[Tooltip("Multiplicador da força vertical quando soltar o espaço cedo (0.5 corta pela metade)")]
		public float jumpCutMultiplier = 0.5f;
		public float fastFallForce = 15.0f;

		private Vector3 velocity;
		private float horizontalInput;
		private float groundedTimer;

		private float currentSpeed; // Controla se está andando ou correndo
		private int jumpsRemaining; // Contador do pulo duplo

		// Variável que vai gravar a "linha" do trilho 2.5D
		private float posicaoZInicial;

		void Start()
		{
			controller = GetComponent<CharacterController>();
			anim = gameObject.GetComponentInChildren<Animator>();

			// Grava o Z exato onde o Cooper nasceu no cenário
			posicaoZInicial = transform.position.z;
			currentSpeed = walkSpeed;
		}

		void Update()
		{
			// 1. Lê o teclado
			horizontalInput = Input.GetAxisRaw("Horizontal");

			// 2. SPRINT (Corrida segurando Shift)
			if (Input.GetKey(KeyCode.LeftShift))
			{
				currentSpeed = sprintSpeed;
			}
			else
			{
				currentSpeed = walkSpeed;
			}

			// 3. Buffer de Chão (Coyote Time) e Recarga de Pulos
			if (controller.isGrounded)
			{
				groundedTimer = 0.2f;
				jumpsRemaining = maxJumps; // Recarrega os pulos ao pisar no chão
			}
			else
			{
				groundedTimer -= Time.deltaTime;
			}

			// ==========================================
			// MECÂNICAS DE PULO (Normal, Duplo e Corte)
			// ==========================================

			// PULO / PULO DUPLO
			if (Input.GetKeyDown(KeyCode.Space))
			{
				// Pode pular se estiver no chão (Coyote) OU se ainda tiver pulos no ar
				if (groundedTimer > 0f || jumpsRemaining > 0)
				{
					// Se gastou no ar (grounded timer já esgotou), desconta do limite
					if (groundedTimer <= 0f)
					{
						jumpsRemaining--;
					}

					velocity.y = jumpForce;
					groundedTimer = 0f; // Zera o timer do chão para entrar no estado de ar imediatamente
				}
			}

			// PULO PROLONGADO (Corte Sensível)
			// Se soltar o espaço enquanto ele ainda estiver ganhando altura, corta a velocidade
			if (Input.GetKeyUp(KeyCode.Space) && velocity.y > 0)
			{
				velocity.y *= jumpCutMultiplier;
			}

			// ==========================================
			// ESTADO: CHÃO E AR (Física + Animação)
			// ==========================================
			if (groundedTimer > 0f) // NO CHÃO
			{
				// Estabiliza a gravidade para o sensor não falhar
				if (velocity.y < 0)
				{
					velocity.y = -2f;
				}

				// --- ANIMAÇÃO ---
				anim.SetBool("IsJumping", false);
				if (Mathf.Abs(horizontalInput) > 0)
				{
					anim.SetInteger("AnimationPar", 1); // Animação de Andar/Correr
				}
				else
				{
					anim.SetInteger("AnimationPar", 0); // Animação Parado
				}
			}
			else // NO AR
			{
				anim.SetBool("IsJumping", true);

				// --- FAST FALL ---
				if (Input.GetKeyDown(KeyCode.S))
				{
					velocity.y = -fastFallForce;
				}
			}

			// 4. Aplica a Gravidade e Move (Usando o currentSpeed)
			velocity.y -= gravity * Time.deltaTime;
			Vector3 finalMovement = new Vector3(horizontalInput * currentSpeed, velocity.y, 0f);
			controller.Move(finalMovement * Time.deltaTime);
		}

		void LateUpdate()
		{
			// 5. Gira o personagem corretamente
			if (horizontalInput > 0)
			{
				transform.eulerAngles = new Vector3(0f, 90f, 0f);
			}
			else if (horizontalInput < 0)
			{
				transform.eulerAngles = new Vector3(0f, -90f, 0f);
			}

			// 6. O CADEADO DO EIXO Z
			Vector3 posicaoTravada = transform.position;
			posicaoTravada.z = posicaoZInicial;
			transform.position = posicaoTravada;
		}

		// 7. FÍSICA DE EMPURRAR BLOCOS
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