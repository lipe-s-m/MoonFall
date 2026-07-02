using Cinemachine;
using System.Collections;
using UnityEngine;

public class ControladorDaPorta : MonoBehaviour
{
	[Header("Referências")]
	public CinemachineVirtualCamera cameraDaPorta;

	[Tooltip("Coloque o número de blocos da porta e arraste todos eles aqui")]
	public GameObject[] portasVisuais; // Agora é um Array (Lista) de objetos

	[Header("Configurações de Movimento")]
	public float distanciaDescida = 3f;
	public float velocidade = 2f;
	public float tempoMostrandoAPorta = 2f;

	private bool jaAbriu = false;

	public void AbrirPorta()
	{
		if (!jaAbriu)
		{
			StartCoroutine(SequenciaDeAbertura());
		}
	}

	private IEnumerator SequenciaDeAbertura()
	{
		jaAbriu = true;

		// 1. A câmera foca na porta
		cameraDaPorta.Priority = 11;

		yield return new WaitForSeconds(1.2f);

		// 2. Calcula o destino final do terminal (Botão)
		Vector3 alvoTerminal = transform.position - new Vector3(0, distanciaDescida, 0);

		// Calcula os destinos de CADA bloco da porta
		Vector3[] alvosPortas = new Vector3[portasVisuais.Length];
		for (int i = 0; i < portasVisuais.Length; i++)
		{
			alvosPortas[i] = portasVisuais[i].transform.position - new Vector3(0, distanciaDescida, 0);
		}

		// 3. O Loop de Movimentação Suave
		// Usamos o terminal como referência de chegada
		while (Vector3.Distance(transform.position, alvoTerminal) > 0.01f)
		{
			// Move o terminal
			transform.position = Vector3.MoveTowards(transform.position, alvoTerminal, velocidade * Time.deltaTime);

			// Move todos os blocos da lista da porta ao mesmo tempo
			for (int i = 0; i < portasVisuais.Length; i++)
			{
				if (portasVisuais[i] != null)
				{
					portasVisuais[i].transform.position = Vector3.MoveTowards(portasVisuais[i].transform.position, alvosPortas[i], velocidade * Time.deltaTime);
				}
			}

			yield return null;
		}

		// 4. Tempo para o jogador ver a passagem livre
		yield return new WaitForSeconds(tempoMostrandoAPorta);

		// 5. Devolve a câmera para o Cooper
		cameraDaPorta.Priority = 9;
	}
}