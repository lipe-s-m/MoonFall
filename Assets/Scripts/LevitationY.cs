using UnityEngine;

public class LevitacaoSciFi : MonoBehaviour
{
	[Header("Flutuação (Sobe e Desce)")]
	public float amplitude = 0.5f; // O quão alto e baixo ele vai
	public float velocidade = 2f;  // A rapidez do loop

	[Header("Rotação no Eixo (Opcional)")]
	[Tooltip("Coloque valores como X=0, Y=20, Z=0 para girar lentamente")]
	public Vector3 velocidadeRotacao = new Vector3(0f, 15f, 0f);

	private Vector3 posicaoInicial;

	void Start()
	{
		// Grava a posição exata onde você colocou o objeto no mapa
		posicaoInicial = transform.position;
	}

	void Update()
	{
		// 1. A Matemática da Levitação
		// Time.time faz o tempo correr, o Seno transforma isso numa onda suave
		float novoY = posicaoInicial.y + Mathf.Sin(Time.time * velocidade) * amplitude;

		// Aplica a nova altura, mantendo as posições X e Z blindadas
		transform.position = new Vector3(posicaoInicial.x, novoY, posicaoInicial.z);

		// 2. A Rotação
		// Gira o objeto suavemente com base no tempo do frame
		transform.Rotate(velocidadeRotacao * Time.deltaTime);
	}
}