using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyAI : MonoBehaviour
{
	[Header("Configurações")]
	public float moveSpeed = 3f;
	public float freezeDuration = 2f;

	private Rigidbody rb;
	private float currentFreezeTimer = 0f;
	private bool isFrozen = false;
	private int direction = -1; // -1 = Esquerda, 1 = Direita

	void Start()
	{
		rb = GetComponent<Rigidbody>();

		// 1. Garante que ele já comece o jogo olhando para o lado certo
		UpdateRotation();
	}

	void FixedUpdate()
	{
		if (isFrozen)
		{
			rb.velocity = new Vector3(0, rb.velocity.y, 0);
			return;
		}

		rb.velocity = new Vector3(direction * moveSpeed, rb.velocity.y, 0);
	}

	void Update()
	{
		if (isFrozen)
		{
			currentFreezeTimer -= Time.deltaTime;
			if (currentFreezeTimer <= 0)
			{
				isFrozen = false;
			}
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		foreach (ContactPoint contact in collision.contacts)
		{
			if (Mathf.Abs(contact.normal.x) > 0.5f)
			{
				direction *= -1;

				// 2. Vira o modelo 3D toda vez que ele bate na parede e inverte a direção
				UpdateRotation();
				break;
			}
		}
	}

	public void FreezeEnemy()
	{
		isFrozen = true;
		currentFreezeTimer = freezeDuration;
	}

	// ==========================================
	// 3. NOVO: Método que controla o giro do corpo
	// ==========================================
	private void UpdateRotation()
	{
		if (direction > 0)
		{
			// Andando para a direita: rotação normal
			transform.eulerAngles = new Vector3(0f, -90f, 0f);
		}
		else if (direction < 0)
		{
			// Andando para a esquerda: vira 180 graus de costas
			transform.eulerAngles = new Vector3(0f, 90f, 0f);
		}
	}
}