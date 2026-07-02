using UnityEngine;
// Precisamos chamar o namespace que você criou para o Cooper

public class ArmadilhaGravidadeLuna : MonoBehaviour
{
	[Header("Sabotagem do Traje (Status do Abismo)")]
	[Tooltip("Dobramos a gravidade para ele cair como uma pedra")]
	public float novaGravidade = 40.0f;

	[Tooltip("O pulo fica curto e pesado")]
	public float novoPulo = 5.0f;

	[Tooltip("A corrida fica frenética para fugir do robô")]
	public float novaVelocidade = 9.0f;

	private bool armadilhaAtivada = false;

	void OnTriggerEnter(Collider other)
	{
		// Se a armadilha ainda não disparou e quem bateu foi o Player
		if (!armadilhaAtivada && other.CompareTag("Player"))
		{
			// Busca o script de backend do Cooper
			AstronautPlayer.AstronautPlayer trajeCooper = other.GetComponent<AstronautPlayer.AstronautPlayer>();

			if (trajeCooper != null)
			{
				// Luna injeta os novos valores na memória do traje em tempo real
				trajeCooper.gravity = novaGravidade;
				trajeCooper.jumpForce = novoPulo;
				trajeCooper.speed = novaVelocidade;

				armadilhaAtivada = true;

				Debug.Log("LUNA: Sobrecarga de gravidade ativada. Boa sorte no escuro.");
			}
		}
	}
}