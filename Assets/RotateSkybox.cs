using UnityEngine;

public class RotateSkybox : MonoBehaviour
{
	[Header("Configuração do Fundo")]
	[Tooltip("Velocidade do movimento. Valores baixos (como 1.5 ou 2) ficam mais naturais.")]
	public float rotationSpeed = 1.5f;

	void Update()
	{
		// Verifica se existe um Skybox ativo na cena
		if (RenderSettings.skybox != null)
		{
			// Pega a rotação atual e soma com a velocidade ao longo do tempo
			RenderSettings.skybox.SetFloat("_Rotation", Time.time * rotationSpeed);
		}
	}
}