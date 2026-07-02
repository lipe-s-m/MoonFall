using UnityEngine;

public class ProjetilLaser : MonoBehaviour
{
	[Header("Configurações")]
	public float velocidade = 40f;
	public float tempoDeVida = 5f;

	void Start()
	{
		Destroy(gameObject, tempoDeVida);
	}

	void Update()
	{
		transform.Translate(Vector3.forward * velocidade * Time.deltaTime);
	}

	// A MÁGICA DA FÍSICA: Usamos o colisor em vez de calcular distância
	void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			// Puxa o script de vida que acabamos de criar no Cooper
			VidaCooper vida = other.GetComponent<VidaCooper>();

			if (vida != null)
			{
				vida.MatarCooper();
			}

			// Destrói o tiro após o acerto
			Destroy(gameObject);
		}
	}
}