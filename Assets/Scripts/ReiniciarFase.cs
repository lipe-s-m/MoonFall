using UnityEngine;
using UnityEngine.SceneManagement; // Obrigatório para fases

public class ReiniciarFase : MonoBehaviour
{
	void Update()
	{
		// Se o jogador apertar a tecla R
		if (Input.GetKeyDown(KeyCode.R))
		{
			Debug.Log("MECÂNICA: Tecla R detectada com sucesso!");

			// Força o tempo a voltar ao normal (caso o jogo tenha congelado)
			Time.timeScale = 1f;

			// Pega o nome da fase atual
			string nomeDaFaseAtual = SceneManager.GetActiveScene().name;
			Debug.Log("MECÂNICA: Tentando recarregar a fase: " + nomeDaFaseAtual);

			// Recarrega a fase
			SceneManager.LoadScene(nomeDaFaseAtual);
		}
	}
}