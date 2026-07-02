using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
	// Variável para guardar a nossa tela vermelha
	public GameObject telaDeMorte;

	// Variável para saber se o jogador já está morto
	private bool estaMorto = false;

	void Update()
	{
		// Se o jogador estiver morto e apertar a tecla "R", a fase recomeça
		if (estaMorto == true && Input.GetKeyDown(KeyCode.R))
		{
			Time.timeScale = 1f; // Faz o tempo do jogo voltar a correr normalmente
			SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Recarrega a fase atual
		}
	}

	// Usando colisão normal (se o perigo não for um Trigger)
	void OnCollisionEnter(Collision colisao)
	{
		if (colisao.gameObject.CompareTag("Enemy") && !estaMorto)
		{
			Morrer();
		}
	}

	// Usando Trigger (se o perigo for uma área, como buraco)
	void OnTriggerEnter(Collider outroObjeto)
	{
		if (outroObjeto.CompareTag("Perigo") && !estaMorto)
		{
			Morrer();
		}
	}

	// Função que executa a morte
	void Morrer()
	{
		estaMorto = true; // Avisa o jogo que o jogador morreu
		telaDeMorte.SetActive(true); // Ativa o Panel vermelho na tela
		Time.timeScale = 0f; // Pausa o jogo (congela tudo)
	}
}