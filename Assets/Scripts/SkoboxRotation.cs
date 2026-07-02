using UnityEngine;

public class SkyboxRotator : MonoBehaviour
{
	public float velocidadeRotacao = 0.5f;

	void Update()
	{
		// O RenderSettings.skybox pega o material que está configurado na iluminação da sua cena
		float rotacaoAtual = RenderSettings.skybox.GetFloat("_Rotation");

		// Adiciona a velocidade baseada no tempo
		RenderSettings.skybox.SetFloat("_Rotation", rotacaoAtual + (velocidadeRotacao * Time.deltaTime));
	}
}