using System.Collections;
using UnityEngine;

public class GerenciadorDaLuna : MonoBehaviour
{
	// Singleton: Facilita para os totens acharem esse script em qualquer lugar da fase
	public static GerenciadorDaLuna Instancia;

	[Header("Configurações do Chefe")]
	[Tooltip("Arraste o objeto principal da Luna aqui")]
	public GameObject objetoLuna;

	[Tooltip("Arraste o script de tiro (ArmaDaLuna) para desligarmos ele")]
	public ArmaDaLuna scriptArma;

	[Tooltip("Quantos totens precisam ser destruídos?")]
	public int totensRestantes = 3;

	[Header("Vitória")]
	[Tooltip("Tela de 'Fase Concluída' ou 'Você Venceu' (Opcional)")]
	public GameObject telaVitoria;

	private void Awake()
	{
		Instancia = this;
	}

	// Os totens vão chamar essa função quando explodirem
	public void RegistrarMorteTotem()
	{
		totensRestantes--;
		Debug.Log("Totem destruído! Faltam: " + totensRestantes);

		// --- MODO FÚRIA ---
		if (scriptArma != null)
		{
			if (totensRestantes == 2)
			{
				scriptArma.quantidadeDeTiros = 4;
				scriptArma.intervaloEntreTiros = 0.1f; // Tiros ficam mais rápidos
				scriptArma.intervaloEntreRajadas = 2.5f; // Pouco mais rápido, mas não impossível
			}
			else if (totensRestantes == 1)
			{
				scriptArma.quantidadeDeTiros = 6;
				scriptArma.intervaloEntreTiros = 0.08f;
				scriptArma.intervaloEntreRajadas = 2.0f; // O limite mínimo de conforto
			}
		}
		// ------------------

		if (totensRestantes <= 0)
		{
			MatarLuna();
		}
	}

	private void MatarLuna()
	{
		Debug.Log("LUNA DERROTADA! Iniciando colapso sistêmico...");
		StartCoroutine(SequenciaDeMorte());
	}

	private IEnumerator SequenciaDeMorte()
	{
		// 1. DESARMA A LUNA: Ela para de atirar na hora
		if (scriptArma != null) scriptArma.enabled = false;

		// 2. TREMOR ÉPICO: Tremor forte e longo para mostrar que o sistema dela quebrou
		if (TremorDeCamera.Instancia != null) TremorDeCamera.Instancia.Tremer(2.0f, 1.0f);

		// 3. A ANIMAÇÃO DE QUEDA E CURTO-CIRCUITO
		float tempoDeMorte = 4f;
		float tempoDecorrido = 0f;
		Vector3 escalaInicial = objetoLuna.transform.localScale;

		while (tempoDecorrido < tempoDeMorte)
		{
			tempoDecorrido += Time.deltaTime;

			// Faz a Luna cair para baixo (Eixo Y negativo) no vazio
			objetoLuna.transform.Translate(Vector3.down * 15f * Time.deltaTime, Space.World);

			// Faz ela girar loucamente no próprio eixo
			objetoLuna.transform.Rotate(Vector3.up * 800f * Time.deltaTime);
			objetoLuna.transform.Rotate(Vector3.right * 300f * Time.deltaTime);

			// Faz ela ir esmaecendo/encolhendo até virar um grão de poeira e sumir
			objetoLuna.transform.localScale = Vector3.Lerp(escalaInicial, Vector3.zero, tempoDecorrido / tempoDeMorte);

			yield return null; // Espera o próximo frame
		}

		// 4. FIM DE JOGO
		objetoLuna.SetActive(false); // Some com o resto dela

		if (telaVitoria != null)
		{
			telaVitoria.SetActive(true); // Abre a tela de Vitória!
		}
	}
}