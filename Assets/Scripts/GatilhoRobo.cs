using System.Collections; // Necessário para usar Coroutines
using UnityEngine;

public class GatilhoRobo : MonoBehaviour
{
	[Header("Atores da Cena")]
	[Tooltip("Arraste o modelo do Robô que tem o script RoboPerseguidor")]
	public RoboPerseguidor scriptDoRobo;

	[Header("Cinematografia Temporária")]
	[Tooltip("Arraste a Câmera Virtual que filma por trás (ela deve começar desligada)")]
	public GameObject cameraCinematicaAtras;

	[Tooltip("Tempo exato que a câmera dramática ficará ativa")]
	public float tempoDaCamera = 3.0f;

	private bool jaAtivou = false;

	void OnTriggerEnter(Collider other)
	{
		// Garante que só o Player ativa, e apenas uma vez
		if (!jaAtivou && other.CompareTag("Player"))
		{
			jaAtivou = true;

			// 1. Dá a ordem para o robô começar a marchar
			if (scriptDoRobo != null)
			{
				scriptDoRobo.IniciarPerseguicao();
			}

			// 2. Dispara a janela de tempo da câmera
			StartCoroutine(GerenciarJanelaDeCamera());
		}
	}

	// O "Timer" Assíncrono da Câmera
	private IEnumerator GerenciarJanelaDeCamera()
	{
		// Liga a câmera de trás
		if (cameraCinematicaAtras != null)
		{
			cameraCinematicaAtras.SetActive(true);
			Debug.Log("CINEMÁTICA: Câmera traseira ativa por " + tempoDaCamera + " segundos.");
		}

		// Faz a Unity esperar exatamente 3 segundos congelando apenas esta linha de código
		yield return new WaitForSeconds(tempoDaCamera);

		// Passados os 3 segundos, desliga a câmera de trás
		if (cameraCinematicaAtras != null)
		{
			cameraCinematicaAtras.SetActive(false);
			Debug.Log("CINEMÁTICA: Tempo esgotado. Retornando para a câmera 2.5D padrão.");
		}
	}
}