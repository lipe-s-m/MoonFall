using UnityEngine;

[ExecuteAlways]
public class LaserSentinela : MonoBehaviour
{
	[Header("Configurações do Laser")]
	public float alcanceLaser = 15f;

	[Tooltip("Coloque X=1 para Direita, X=-1 para Esquerda, Y=-1 para Baixo")]
	public Vector3 direcaoDoLaser = new Vector3(1f, 0f, 0f); // O padrão agora é atirar para a direita

	[Header("Interface (UI)")]
	public GameObject telaGameOver;

	private LineRenderer lineRenderer;
	private bool jogadorMorto = false;

	void Start()
	{
		lineRenderer = GetComponent<LineRenderer>();
	}

	void Update()
	{
		if (lineRenderer == null) return;

		if (Application.isPlaying && jogadorMorto) return;

		lineRenderer.SetPosition(0, transform.position);

		RaycastHit hit;

		// MUDANÇA: Agora o Raycast usa a sua variável direcaoDoLaser em vez de Vector3.down
		if (Physics.Raycast(transform.position, direcaoDoLaser, out hit, alcanceLaser))
		{
			lineRenderer.SetPosition(1, hit.point);

			if (Application.isPlaying && hit.collider.CompareTag("Player"))
			{
				Debug.Log("LUNA TE ACHOU! Ativando tela de Game Over...");
				jogadorMorto = true;

				if (telaGameOver != null)
				{
					telaGameOver.SetActive(true);
				}
			}
		}
		else
		{
			// MUDANÇA: O limite do laser no vazio também usa a direcaoDoLaser
			lineRenderer.SetPosition(1, transform.position + (direcaoDoLaser.normalized * alcanceLaser));
		}
	}
}