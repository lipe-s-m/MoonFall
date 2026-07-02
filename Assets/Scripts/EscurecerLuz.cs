using UnityEngine;

public class EscurecerLuz : MonoBehaviour
{
	[Header("Configuração da Luz")]
	[Tooltip("Arraste a luz que você quer apagar (Directional Light, Point Light, etc)")]
	public Light luzAlvo;

	[Tooltip("A intensidade final que a luz vai ter (0 = breu total)")]
	public float intensidadeFinal = 0.1f;

	[Tooltip("Velocidade com que a luz se apaga (números maiores = mais rápido)")]
	public float velocidadeFade = 1.0f;

	[Header("Conexão com a Luna")]
	[Tooltip("Arraste o robô da Luna para cá para ela começar a andar")]
	public LunaScannerFixo scriptDaLuna;

	private bool jogadorEntrou = false;

	void OnTriggerEnter(Collider other)
	{
		// Se quem tocou na área invisível tem a Tag "Player", o gatilho ativa
		if (other.CompareTag("Player") && !jogadorEntrou)
		{
			jogadorEntrou = true;

			// ATIVA A LUNA: Chama o mecanismo de patrulha no tempo exato do apagão
			if (scriptDaLuna != null)
			{
				scriptDaLuna.LigarRobo();
			}
		}
	}

	void Update()
	{
		// Se o gatilho foi ativado e a luz existe, começa a apagar
		if (jogadorEntrou && luzAlvo != null)
		{
			// Diminui a intensidade suavemente a cada frame
			luzAlvo.intensity = Mathf.MoveTowards(luzAlvo.intensity, intensidadeFinal, velocidadeFade * Time.deltaTime);
		}
	}
}