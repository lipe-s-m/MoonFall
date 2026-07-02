using UnityEngine;

public class RoboPerseguidor : MonoBehaviour
{
	[Header("Configurações da Perseguição")]
	public float velocidade = 3.5f;
	public bool perseguindo = false;

	[Header("Direção")]
	public bool andarParaDireita = true;

	// A variável que vai controlar a animação
	private Animator anim;

	private float posicaoYInicial;
	private float posicaoZInicial;

	void Start()
	{
		posicaoYInicial = transform.position.y;
		posicaoZInicial = transform.position.z;

		// Pega o cérebro de animação do robô automaticamente
		anim = GetComponentInChildren<Animator>();
	}

	void Update()
	{
		if (!perseguindo) return;

		// Movimento
		float direcaoX = andarParaDireita ? 1f : -1f;
		Vector3 novaPosicao = transform.position;
		novaPosicao.x += direcaoX * velocidade * Time.deltaTime;

		novaPosicao.y = posicaoYInicial;
		novaPosicao.z = posicaoZInicial;

		transform.position = novaPosicao;

		// Vira o rosto
		if (andarParaDireita)
			transform.eulerAngles = new Vector3(0f, 90f, 0f);
		else
			transform.eulerAngles = new Vector3(0f, -90f, 0f);
	}

	public void IniciarPerseguicao()
	{
		perseguindo = true;

		// ==========================================
		// LIGA A ANIMAÇÃO DE ANDAR!
		// ==========================================
		if (anim != null)
		{
			anim.SetBool("IsWalking", true);
		}
	}
}