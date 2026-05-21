using UnityEngine;
using UnityEngine.UI; // 1. IMPORTANTE: Adicione esta biblioteca para acessar a UI

public class FlashlightSystem : MonoBehaviour
{
	[Header("Referências")]
	public Light flashlight;
	public Image energyBarUI; // 2. Adicione a variável da barra de energia

	[Header("Atributos da Bateria")]
	public float maxEnergy = 100f;
	public float currentEnergy;

	public float drainRate = 15f;
	public float rechargeRate = 10f;

	private bool isLightOn = false;

	void Start()
	{
		currentEnergy = maxEnergy;

		if (flashlight != null)
		{
			flashlight.enabled = isLightOn;
		}
	}

	void Update()
	{
		HandleInput();
		ManageEnergy();
		UpdateUI(); // 3. Chame a atualização da UI a cada frame
	}

	private void HandleInput()
	{
		if (Input.GetKeyDown(KeyCode.F))
		{
			if (currentEnergy > 0)
			{
				isLightOn = !isLightOn;

				if (flashlight != null)
					flashlight.enabled = isLightOn;
			}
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

				if (currentEnergy > maxEnergy)
				{
					currentEnergy = maxEnergy;
				}
			}
		}
	}

	private void TurnOffLight()
	{
		isLightOn = false;
		if (flashlight != null)
			flashlight.enabled = false;
	}

	// 4. O método que faz a mágica matemática
	private void UpdateUI()
	{
		if (energyBarUI != null)
		{
			// O fillAmount da Unity exige um valor entre 0.0 e 1.0 (uma porcentagem)
			// Dividir a energia atual pela máxima cria exatamente essa porcentagem.
			energyBarUI.fillAmount = currentEnergy / maxEnergy;
		}
	}
}