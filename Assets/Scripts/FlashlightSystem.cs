using UnityEngine;
using UnityEngine.UI;

public class FlashlightSystem : MonoBehaviour
{
	[Header("Refer�ncias")]
	public Light flashlight;
	public Image energyBarUI;

	[Header("Atributos da Bateria")]
	public float maxEnergy = 100f;
	public float currentEnergy;
	public float drainRate = 15f;
	public float rechargeRate = 10f;

	[Header("Atributos do Feixe de Luz")]
	public float lightRange = 15f;     // Dist�ncia que a luz alcan�a
	public float lightThickness = 1.5f; // Espessura do cone de luz (SphereCast)

	// 1. Crie essa vari�vel l� no topo do script, junto com as outras:
	[Header("Visual da Lanterna")]
	public GameObject modeloDaLanterna;

	private bool isLightOn = false;

	void Start()
	{
		currentEnergy = maxEnergy;
		if (flashlight != null) flashlight.enabled = isLightOn;
		if (modeloDaLanterna != null) modeloDaLanterna.SetActive(isLightOn);
	}

	void Update()
	{
		HandleInput();
		ManageEnergy();
		UpdateUI();

		// NOVIDADE: Checa os inimigos se a luz estiver ligada
		if (isLightOn && currentEnergy > 0)
		{
			CheckForEnemies();
		}
	}

	private void HandleInput()
	{
		if (Input.GetKeyDown(KeyCode.F) && currentEnergy > 0)
		{
			isLightOn = !isLightOn;
			if (flashlight != null) flashlight.enabled = isLightOn;
			if (modeloDaLanterna != null) modeloDaLanterna.SetActive(isLightOn);
		}
	}

	private void ManageEnergy()
	{
		if (isLightOn)
		{
			currentEnergy -= drainRate * Time.deltaTime;
			if (currentEnergy <= 0)
			{
				currentEnergy = 0;
				TurnOffLight();
			}
		}
		else
		{
			if (currentEnergy < maxEnergy)
			{
				currentEnergy += rechargeRate * Time.deltaTime;
				if (currentEnergy > maxEnergy) currentEnergy = maxEnergy;
			}
		}
	}

	private void TurnOffLight()
	{
		isLightOn = false;
		if (flashlight != null) flashlight.enabled = false;
		if (modeloDaLanterna != null) modeloDaLanterna.SetActive(false);
	}

	private void UpdateUI()
	{
		if (energyBarUI != null)
		{
			energyBarUI.fillAmount = currentEnergy / maxEnergy;
		}
	}

	// ==========================================
	// A M�GICA DA DETEC��O
	// ==========================================
	// ==========================================
	// A M�GICA DA DETEC��O (Atualizada)
	// ==========================================
	private void CheckForEnemies()
{
    RaycastHit hit;

    if (Physics.SphereCast(flashlight.transform.position, lightThickness, flashlight.transform.forward, out hit, lightRange))
    {
        // 1. Bateu no Inimigo? Congela!
        if (hit.collider.CompareTag("Enemy"))
        {
            EnemyAI enemy = hit.collider.GetComponent<EnemyAI>();
            if (enemy != null) enemy.FreezeEnemy();
        }

        // 2. Bateu no Botão da porta? Abre!
        else if (hit.collider.CompareTag("Terminal"))
        {
            ControladorDaPorta porta = hit.collider.GetComponent<ControladorDaPorta>();
            if (porta != null) porta.AbrirPorta();
        }

        // 3. Bateu nos itens vulneráveis? QUEIMA E MUDA DE COR!
        else if (hit.collider.CompareTag("VulneravelALuz"))
        {
            // Pega o nosso novo script que está preso no objeto que o raio bateu
            ObjetoVulneravel item = hit.collider.GetComponent<ObjetoVulneravel>();
            
            // Se ele tiver o script, chama a função de tomar dano
            if (item != null)
            {
                item.ReceberLuz();
            }
        }
    }
}
}
