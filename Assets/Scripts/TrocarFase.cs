using UnityEngine;
using UnityEngine.SceneManagement; // Biblioteca obrigatória para carregar fases

public class TrocarFase : MonoBehaviour
{
	[Header("Configuração da Transição")]
	[Tooltip("Digite o nome exato da próxima fase (ex: Fase_3)")]
	public string nomeDaProximaFase;

	void OnTriggerEnter(Collider other)
	{
		// Verifica se quem encostou no bloco tem a Tag "Player"
		if (other.CompareTag("Player"))
		{
			Debug.Log("Jogador tocou no bloco! Carregando: " + nomeDaProximaFase);

			// Carrega a cena pelo nome digitado no Inspector
			SceneManager.LoadScene(nomeDaProximaFase);
		}
	}
}