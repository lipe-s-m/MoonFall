using UnityEngine;

public class ObjetoVulneravel : MonoBehaviour
{
	[Header("Configurações de Dano")]
	public float tempoDeVida = 1.5f;
	public Color corDeDano = Color.red;

	private float tempoAtual;
	private MeshRenderer renderizador;
	private Color corOriginal;

	// Variável para guardar o tamanho inicial
	private Vector3 escalaOriginal;

	void Start()
	{
		tempoAtual = tempoDeVida;

		// Salva o tamanho que o totem tem quando o jogo começa
		escalaOriginal = transform.localScale;

		renderizador = GetComponentInChildren<MeshRenderer>();

		if (renderizador != null)
		{
			corOriginal = renderizador.material.color;
		}
	}

	void Update()
	{
		// Se não estiver tomando dano, a cor volta suavemente ao normal
		if (renderizador != null)
		{
			renderizador.material.color = Color.Lerp(renderizador.material.color, corOriginal, Time.deltaTime * 5f);
		}
	}

	public void ReceberLuz()
	{
		// 1. COR: Fica com a cor de dano na hora
		if (renderizador != null)
		{
			renderizador.material.color = corDeDano;
		}

		// 2. MICRO-SHAKE: Dá uma tremedeira bem leve e rápida na tela (Feedback de impacto)
		if (TremorDeCamera.Instancia != null)
		{
			TremorDeCamera.Instancia.Tremer(0.1f, 0.1f);
		}

		// Tira a vida do totem
		tempoAtual -= Time.deltaTime;

		// 3. ENCOLHIMENTO (Derretimento): O totem vai diminuindo de tamanho
		float proporcaoVida = tempoAtual / tempoDeVida; // Calcula uma porcentagem de 1 a 0
		transform.localScale = escalaOriginal * proporcaoVida;

		// 6. MORTE COM MARGEM DE SEGURANÇA (40% da vida inicial)
		if (tempoAtual <= (tempoDeVida * 0.4f))
		{
			// Tremor forte da explosão final
			if (TremorDeCamera.Instancia != null)
			{
				TremorDeCamera.Instancia.Tremer(0.4f, 0.6f);
			}

			// Avisa o juiz
			if (GerenciadorDaLuna.Instancia != null)
			{
				GerenciadorDaLuna.Instancia.RegistrarMorteTotem();
			}

			Destroy(gameObject);
		}

	}
}