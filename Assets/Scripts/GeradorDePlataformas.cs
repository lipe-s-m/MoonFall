using UnityEngine;

public class GeradorDePlataformas : MonoBehaviour
{
	[Header("Referências")]
	[Tooltip("Arraste o objeto do seu Jogador aqui!")]
	public Transform jogador;

	public GameObject plataformaPrefab;

	[Header("Dificuldade do Pulo")]
	public float distanciaMinimaY = 1f;
	public float distanciaMaximaY = 3f;

	[Header("Gap Horizontal")]
	public float tempoMinimo = 1.5f;
	public float tempoMaximo = 2.5f;

	[Header("Limites da Tela")]
	public float alturaMaxima = 4f;
	public float alturaMinima = -3f;

	private float tempoParaProxima;
	private float tempoDecorrido;
	private float ultimoY;

	void Start()
	{
		ultimoY = alturaMinima;
		SortearNovoTempo();
	}

	void Update()
	{
		tempoDecorrido += Time.deltaTime;

		if (tempoDecorrido >= tempoParaProxima)
		{
			GerarPlataforma();
			SortearNovoTempo();
			tempoDecorrido = 0f;
		}
	}

	void GerarPlataforma()
	{
		// --- SISTEMA DE RESGATE DO JOGADOR ---
		if (jogador != null && (ultimoY - jogador.position.y) > distanciaMaximaY)
		{
			ultimoY = jogador.position.y;
		}
		// -------------------------------------

		// Sorteia o tamanho do salto (sempre vai ter no mínimo a 'distanciaMinimaY' de diferença)
		float variacaoDeAltura = Random.Range(distanciaMinimaY, distanciaMaximaY);

		// Sorteia a direção (50% de chance para cada lado)
		bool vaiSubir = Random.value > 0.5f;

		// --- INTELIGÊNCIA DE BORDA ---
		// Se ela escolheu subir, mas o cálculo vai ultrapassar o teto... OBRIGA a descer!
		if (vaiSubir && (ultimoY + variacaoDeAltura > alturaMaxima))
		{
			vaiSubir = false;
		}
		// Se ela escolheu descer, mas o cálculo vai furar o chão... OBRIGA a subir!
		else if (!vaiSubir && (ultimoY - variacaoDeAltura < alturaMinima))
		{
			vaiSubir = true;
		}

		// Agora sim, aplica o movimento garantindo que a altura mudou!
		if (vaiSubir)
		{
			ultimoY += variacaoDeAltura;
		}
		else
		{
			ultimoY -= variacaoDeAltura;
		}

		// Clamp apenas como rede de segurança extrema
		ultimoY = Mathf.Clamp(ultimoY, alturaMinima, alturaMaxima);

		Vector3 posicaoDeNascimento = new Vector3(transform.position.x, ultimoY, transform.position.z);
		Instantiate(plataformaPrefab, posicaoDeNascimento, Quaternion.identity);
	}

	void SortearNovoTempo()
	{
		tempoParaProxima = Random.Range(tempoMinimo, tempoMaximo);
	}
}