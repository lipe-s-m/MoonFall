using System.Collections;
using UnityEngine;

public class GatilhoArenaBoss : MonoBehaviour
{
	[Header("Controle da Câmera")]
	public ControladorDeCameraArena scriptDaCamera;

	[Header("Paredes da Arena")]
	public Transform paredeEsquerda;
	public Transform paredeDireita;
	public float velocidadeSubida = 10f;
	public float alturaFinalDasParedes = 0f;

	[Header("Início da Batalha (Inimigo e Fase)")]
	[Tooltip("Arraste o objeto que contém o script GeradorDePlataformas")]
	public GeradorDePlataformas geradorDePlataformas;

	[Header("Inimigos Terrestres")]
	[Tooltip("Arraste o inimigo do chão que tem o script EnemyAI")]
	public MonoBehaviour scriptDoInimigo; // MonoBehaviour aceita qualquer script!

	[Tooltip("Arraste o modelo principal da Luna (o Chefão)")]
	public GameObject lunaChefao;

	private bool arenaAtivada = false;

	void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && !arenaAtivada)
		{
			arenaAtivada = true;
			Debug.Log("Arena Trancada! O Chefão acordou!");

			// 1. TRAVA A CÂMERA NO CHEFE
			if (scriptDaCamera != null) scriptDaCamera.cameraTravadaNoChefe = true;

			// 2. SOBE AS PAREDES
			if (paredeEsquerda != null) StartCoroutine(SubirParede(paredeEsquerda));
			if (paredeDireita != null) StartCoroutine(SubirParede(paredeDireita));

			// 3. LIGA O GERADOR DE PLATAFORMAS
			if (geradorDePlataformas != null) geradorDePlataformas.enabled = true;

			// 4. FAZ A LUNA APARECER E COMEÇAR A ATACAR
			if (lunaChefao != null) lunaChefao.SetActive(true);

			// 5. ACORDA O INIMIGO DO CHÃO (Liga o script EnemyAI)
			if (scriptDoInimigo != null) scriptDoInimigo.enabled = true;
		}
	}

	IEnumerator SubirParede(Transform parede)
	{
		parede.gameObject.SetActive(true);

		Vector3 destino = new Vector3(parede.position.x, alturaFinalDasParedes, parede.position.z);

		while (Vector3.Distance(parede.position, destino) > 0.05f)
		{
			parede.position = Vector3.MoveTowards(parede.position, destino, velocidadeSubida * Time.deltaTime);
			yield return null;
		}

		parede.position = destino;
	}
}