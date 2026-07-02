using UnityEngine;
// using UnityEngine.SceneManagement; // Usaremos isso na Entrega 2 para carregar a próxima cena

public class LevelExit : MonoBehaviour
{
	// OnTriggerEnter é ativado no exato frame em que algo entra no cubo "fantasma"
	private void OnTriggerEnter(Collider other)
	{
		// Verifica se quem encostou na porta foi o protagonista (usando a tag)
		if (other.CompareTag("Player"))
		{
			// Como ainda não temos a Fase 2 montada, mandamos um aviso pro console
			Debug.Log("Fase 1 Concluída! Sucesso! Preparando para carregar a Fase 2...");

			// Na próxima entrega, você vai descomentar a linha abaixo para o jogo trocar de tela:
			// SceneManager.LoadScene("NomeDaSuaCenaDaFase2");
		}
	}
}