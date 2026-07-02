using UnityEngine;

public class GatilhoEscuridao : MonoBehaviour
{
	[Tooltip("Arraste a Directional Light da sua cena para cá")]
	public Light luzPrincipal;

	[Tooltip("Velocidade com que a luz se apaga")]
	public float velocidadeEscurecimento = 2f;

	private bool jogadorEntrou = false;

	void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			Debug.Log("Passou no cubo!");
			jogadorEntrou = true;
		}
	}

	void Update()
	{
		// Se o jogador entrou, apaga a luz suavemente até chegar a 0
		if (jogadorEntrou && luzPrincipal != null)
		{
			luzPrincipal.intensity = Mathf.Lerp(luzPrincipal.intensity, 0f, Time.deltaTime * velocidadeEscurecimento);
		}
	}
}