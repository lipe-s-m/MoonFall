using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
	[Header("Configurações de Movimento")]
	public float moveSpeed = 6f;
	
    [Tooltip("Quanto maior o valor, mais 'escorregadio' e pesado ele fica (0.1 a 0.3 é o ideal)")]
	public float movementSmoothTime = 0.15f;

    [Header("Configurações de Pulo")]
    public float jumpForce = 5f;
    [Tooltip("Força extra aplicada quando o jogador aperta 'S' no ar para cair rápido")]
    public float fastFallForce = 12f;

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
		horizontalInput = Input.GetAxisRaw("Horizontal");

		CheckGrounded();

        // MECÂNICA DE PULO NORMAL
		if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
		{
			rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
		}

        // NOVA MECÂNICA: FORÇAR DESCIDA (Fast Fall)
        // Se apertar 'S' E NÃO estiver no chão (está no ar)
        if (Input.GetKeyDown(KeyCode.S) && !isGrounded)
        {
            // 1. Zeramos a velocidade vertical atual (Y) para matar qualquer inércia de subida
            rb.velocity = new Vector3(rb.velocity.x, 0f, 0f);

            // 2. Aplicamos um forte impulso para baixo
            rb.AddForce(Vector3.down * fastFallForce, ForceMode.Impulse);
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