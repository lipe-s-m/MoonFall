using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
	[Header("Configurações de Movimento")]
	public float moveSpeed = 6f;
	public float jumpForce = 5f;

	[Tooltip("Quanto maior o valor, mais 'escorregadio' e pesado ele fica (0.1 a 0.3 é o ideal)")]
	public float movementSmoothTime = 0.15f;

	[Header("Detecção de Chão")]
	public float raycastDistance = 1.1f;
	public LayerMask groundLayer;

	private Rigidbody rb;
	private float horizontalInput;
	private bool isGrounded;

	// Variável de referência exigida pelo SmoothDamp (ela guarda a velocidade atual internamente)
	private float velocityX = 0f;

	void Start()
	{
		rb = GetComponent<Rigidbody>();
	}

	void Update()
	{
		// Usamos GetAxisRaw para receber 0, 1 ou -1 instantaneamente.
		// A suavidade será calculada matematicamente pelo nosso código, dando mais controle.
		horizontalInput = Input.GetAxisRaw("Horizontal");

		CheckGrounded();

		if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
		{
			rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

		}
	}

	void FixedUpdate()
	{
		// 1. Qual é a velocidade máxima que queremos atingir?
		float targetSpeed = horizontalInput * moveSpeed;

		// 2. Calcula a inércia (SmoothDamp cria uma transição suave da velocidade atual para a desejada)
		float smoothedSpeed = Mathf.SmoothDamp(rb.velocity.x, targetSpeed, ref velocityX, movementSmoothTime);

		// 3. Aplica a velocidade suavizada no eixo X, mantém o Y normal (gravidade) e trava o Z (2.5D)
		rb.velocity = new Vector3(smoothedSpeed, rb.velocity.y, 0f);
	}

	void CheckGrounded()
	{
		isGrounded = Physics.Raycast(transform.position, Vector3.down, raycastDistance, groundLayer);
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawLine(transform.position, transform.position + Vector3.down * raycastDistance);
	}
}