using UnityEngine;

public class VidaCooper : MonoBehaviour
{
	[Header("Interface")]
	public GameObject telaGameOver;

	public void MatarCooper()
	{
		Debug.Log("Cooper foi atingido! Fim de jogo.");

		if (telaGameOver != null)
		{
			telaGameOver.SetActive(true);
		}

		// Em vez de destruir, apenas desativamos para não quebrar a câmera
		gameObject.SetActive(false);
	}
}