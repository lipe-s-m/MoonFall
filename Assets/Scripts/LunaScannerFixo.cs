using System.Collections;
using UnityEngine;

public class LunaScannerFixo : MonoBehaviour
{
	[Header("Caminho (Waypoints)")]
	public Transform pontoInicio;
	public Transform pontoMeio;
	public Transform pontoFim;

	[Header("Configurações do Robô")]
	public float velocidade = 3f;

	[Header("Configurações do Scanner (Luz)")]
	[Tooltip("Arraste o componente Light da sua Spotlight para cá")]
	public Light luzDoOlho;

	[Tooltip("Quantos segundos a luz fica varrendo a sala")]
	public float tempoDeScanner = 4f;

	[Tooltip("Abertura da varredura (ex: 45 graus para cada lado)")]
	public float anguloVarredura = 45f;

	[Tooltip("Rapidez com que a luz vai e volta")]
	public float velocidadeDaLuz = 2f;

	[Tooltip("A grossura do tubo invisível de colisão da luz (em metros)")]
	public float espessuraDoFeixe = 2f;

	[Header("Interface (UI)")]
	[Tooltip("Arraste a sua Tela de Game Over (Canvas) para cá")]
	public GameObject telaGameOver;

	private Quaternion rotacaoOriginalLuz;
	private bool jogadorMorto = false; // Trava para o jogo não tentar morrer várias vezes
	private bool patrulhaIniciada = false;

	void Start()
	{
		if (luzDoOlho != null)
		{
			luzDoOlho.enabled = false;
			rotacaoOriginalLuz = luzDoOlho.transform.localRotation;
		}

		transform.position = pontoInicio.position;
	}
	// O Gatilho vai chamar essa função!
	public void LigarRobo()
	{
		if (!patrulhaIniciada) // Só liga se já não estiver ligada
		{
			patrulhaIniciada = true;
			StartCoroutine(RotinaDePatrulhaInfinita());
		}
	}
	IEnumerator RotinaDePatrulhaInfinita()
	{
		while (true)
		{

			if (jogadorMorto) yield break; // Interrompe tudo se o Cooper morrer


			// 1. IDA: Início -> Meio
			yield return StartCoroutine(MoverPara(pontoMeio.position));

			// 2. SCANNER NO MEIO
			yield return StartCoroutine(ExecutarScanner());

			// 3. IDA: Meio -> Fim
			yield return StartCoroutine(MoverPara(pontoFim.position));
			yield return new WaitForSeconds(1f);

			if (jogadorMorto) yield break;

			// 4. VOLTA: Fim -> Meio
			yield return StartCoroutine(MoverPara(pontoMeio.position));

			// 5. SCANNER NO MEIO DE VOLTA
			yield return StartCoroutine(ExecutarScanner());

			// 6. VOLTA: Meio -> Início
			yield return StartCoroutine(MoverPara(pontoInicio.position));
			yield return new WaitForSeconds(1f);
		}
	}

	IEnumerator MoverPara(Vector3 destino)
	{
		while (Vector3.Distance(transform.position, destino) > 0.05f)
		{
			if (jogadorMorto) yield break;
			transform.position = Vector3.MoveTowards(transform.position, destino, velocidade * Time.deltaTime);
			yield return null;
		}
		transform.position = destino;
	}

	IEnumerator ExecutarScanner()
	{
		if (luzDoOlho != null)
		{
			luzDoOlho.enabled = true;

			float tempoPassado = 0f;
			while (tempoPassado < tempoDeScanner)
			{
				if (jogadorMorto) yield break;

				// Faz o movimento de pêndulo da luz
				float giro = Mathf.Sin(tempoPassado * velocidadeDaLuz) * anguloVarredura;
				luzDoOlho.transform.localRotation = rotacaoOriginalLuz * Quaternion.Euler(0, giro, 0);

				// MÁGICA 1: Desenha uma linha vermelha na aba SCENE para você ver onde a física está batendo!
				Debug.DrawRay(luzDoOlho.transform.position, luzDoOlho.transform.forward * luzDoOlho.range, Color.red);

				// 1. Atira o tubo grosso totalmente RETO
				// 1. Atira o tubo grosso totalmente RETO
				RaycastHit[] acertos = Physics.SphereCastAll(
					 luzDoOlho.transform.position,
					 espessuraDoFeixe,
					 luzDoOlho.transform.forward,
					 luzDoOlho.range
				);

				bool cooperNaLuz = false;
				float distanciaCooper = 9999f;

				// 2. Primeiro, varre a lista só para descobrir se o Cooper foi tocado pelo tubo
				foreach (RaycastHit hit in acertos)
				{
					if (hit.collider.CompareTag("Player"))
					{
						cooperNaLuz = true;
						distanciaCooper = hit.distance;
						break;
					}
				}

				// 3. O Cooper está dentro da luz! Vamos checar se ele está escondido atrás de uma CAIXA
				if (cooperNaLuz)
				{
					bool cooperEstaProtegido = false;

					foreach (RaycastHit hit in acertos)
					{
						// Se bateu em algo que NÃO é o Cooper, NÃO é gatilho e NÃO é o corpo da Luna...
						if (!hit.collider.CompareTag("Player") && !hit.collider.isTrigger && !hit.collider.transform.IsChildOf(this.transform))
						{
							// Se esse objeto está MAIS PERTO da luz do que o Cooper
							if (hit.distance < distanciaCooper)
							{
								// A MÁGICA CONTRA O CHÃO:
								// hit.normal é a direção para a qual a superfície aponta. 
								// O chão aponta pra cima (Y=1). Paredes/Caixas apontam pros lados (Y=0).
								// Se o Y for menor que 0.5, é um obstáculo em pé (parede/caixa), então protege o Cooper!
								if (Mathf.Abs(hit.normal.y) < 0.5f)
								{
									cooperEstaProtegido = true;
									Debug.DrawLine(luzDoOlho.transform.position, hit.point, Color.green);
									break;
								}
							}
						}
					}

					// O Veredito
					if (!cooperEstaProtegido)
					{
						// O tubo pegou o Cooper e não tinha nenhuma parede na frente!
						Debug.Log("LUNA VIU O COOPER!");
						jogadorMorto = true;
						if (telaGameOver != null) telaGameOver.SetActive(true);
					}
				}

				tempoPassado += Time.deltaTime;
				yield return null;
			}

			luzDoOlho.enabled = false;
			luzDoOlho.transform.localRotation = rotacaoOriginalLuz;
		}
	}
}