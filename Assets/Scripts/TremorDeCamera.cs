using System.Collections;
using UnityEngine;

public class TremorDeCamera : MonoBehaviour
{
	// Singleton: Isso permite que qualquer outro script ache a câmera instantaneamente
	public static TremorDeCamera Instancia;

	private void Awake()
	{
		Instancia = this;
	}

	// Função pública que recebe o tempo de tremor e a força
	public void Tremer(float duracao, float magnitude)
	{
		StartCoroutine(RotinaDeTremor(duracao, magnitude));
	}

	private IEnumerator RotinaDeTremor(float duracao, float magnitude)
	{
		// Salva a posição exata da câmera antes de começar a tremer
		Vector3 posicaoOriginal = transform.localPosition;
		float tempoPassado = 0.0f;

		while (tempoPassado < duracao)
		{
			// Sorteia posições aleatórias para simular a vibração
			float x = Random.Range(-1f, 1f) * magnitude;
			float y = Random.Range(-1f, 1f) * magnitude;

			transform.localPosition = new Vector3(posicaoOriginal.x + x, posicaoOriginal.y + y, posicaoOriginal.z);

			tempoPassado += Time.deltaTime;
			yield return null;
		}

		// Devolve a câmera exatamente para o lugar original quando acabar
		transform.localPosition = posicaoOriginal;
	}
}