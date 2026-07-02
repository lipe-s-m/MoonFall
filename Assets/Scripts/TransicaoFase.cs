using UnityEngine;
using UnityEngine.SceneManagement; // Obrigatório para manipular cenas!

public class TransicaodeFase : MonoBehaviour
{
	[Header("Configuração")]
	[Tooltip("Digite o nome exato da cena que deve ser carregada")]
	public string nomeDaProximaFase;

	// Essa função é ativada quando o jogador encosta no objeto
	private void OnTriggerEnter2D(Collider2D colisao)
	{
		// Verifica se quem bateu foi o jogador
		if (colisao.CompareTag("Player"))
		{
			CarregarProximaFase();
		}
	}

	// Essa função também pode ser chamada por botões ou chefes derrotados
	public void CarregarProximaFase()
	{
		Debug.Log("Carregando a fase: " + nomeDaProximaFase);
		SceneManager.LoadScene(nomeDaProximaFase);
	}
}