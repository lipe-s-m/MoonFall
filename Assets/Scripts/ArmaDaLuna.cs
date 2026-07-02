using System.Collections;
using UnityEngine;

public class ArmaDaLuna : MonoBehaviour
{
	[Header("Referências")]
	public GameObject prefabDoTiro;
	public Transform pontoDeDisparo;
	public Transform alvoCooper;
	private float cronometroDeTiro;

	[Header("Configuração dos Disparos")]
	public int quantidadeDeTiros = 3;
	public float intervaloEntreRajadas = 3.0f; // Tempo que ela espera entre uma rajada e outra
	public float intervaloEntreTiros = 0.15f;   // Tempo entre cada bala da rajada

	void Update()
	{
		cronometroDeTiro -= Time.deltaTime;

		if (cronometroDeTiro <= 0f)
		{
			IniciarAtaqueDeTiros();
			// Agora usa o intervalo longo entre rajadas aqui
			cronometroDeTiro = intervaloEntreRajadas;
		}
	}
	// ----------------------------------

	public void IniciarAtaqueDeTiros()
	{
		StartCoroutine(RotinaDeDisparos());
	}

	private IEnumerator RotinaDeDisparos()
	{
		Debug.Log("Luna mirou e vai atirar!");

		for (int i = 0; i < quantidadeDeTiros; i++)
		{
			DispararUmTiro();
			yield return new WaitForSeconds(intervaloEntreTiros);
		}
	}

	private void DispararUmTiro()
	{
		// 1. O canhão vira e "olha" fisicamente para o Cooper no espaço 3D
		pontoDeDisparo.LookAt(alvoCooper.position);

		// 2. Instanciamos a cápsula já com essa exata rotação apontada para a tela
		Instantiate(prefabDoTiro, pontoDeDisparo.position, pontoDeDisparo.rotation);
	}
}