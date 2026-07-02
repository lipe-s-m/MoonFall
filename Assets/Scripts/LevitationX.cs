using UnityEngine;

public class MovimentoLateralSciFi : MonoBehaviour
{
	[Header("Movimento Lateral (Esquerda/Direita)")]
	public float amplitude = 3f; // Distância máxima que ele vai para cada lado
	public float velocidade = 2f;  // Rapidez do vai e vem

	[Header("Rotação no Eixo (Opcional)")]
	[Tooltip("Coloque valores como X=0, Y=20, Z=0 para girar lentamente")]
	public Vector3 velocidadeRotacao = new Vector3(0f, 0f, 0f);

	private Vector3 posicaoInicial;

	void Start()
	{
		// Grava a posição exata onde o objeto nasceu no mapa
		posicaoInicial = transform.position;
	}

	void Update()
	{
		// 1. A Matemática do Pêndulo Horizontal
		// A onda senoidal agora gera um valor para o eixo X
		float novoX = posicaoInicial.x + Mathf.Sin(Time.time * velocidade) * amplitude;

		// Aplica o novo X, garantindo que o Y (altura) e o Z (profundidade) fiquem travados
		transform.position = new Vector3(novoX, posicaoInicial.y, posicaoInicial.z);

		// 2. A Rotação (Se quiser que um laser ou obstáculo fique girando)
		transform.Rotate(velocidadeRotacao * Time.deltaTime);
	}
}