using UnityEngine;
using UnityEngine.SceneManagement;

public class ControleMenu : MonoBehaviour
{
	void Update()
	{
		// Verifica se a tecla E foi pressionada (para Entrar/Jogar)
		if (Input.GetKeyDown(KeyCode.E))
		{
			// Lembre-se de colocar o nome exato da sua cena de jogo aqui!
			SceneManager.LoadScene("LUNA");
		}

		// Verifica se a tecla Q foi pressionada (para Sair/Quit)
		if (Input.GetKeyDown(KeyCode.Q))
		{
			Debug.Log("O jogo fechou!"); // Aviso no Console
			Application.Quit(); // Fecha o jogo quando estiver compilado
		}
	}
}