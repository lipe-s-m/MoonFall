using UnityEngine;

public class LanternaDestruidora : MonoBehaviour
{
    [Header("Configurações da Luz")]
    [Tooltip("Arraste a sua Câmera (se for 1ª pessoa) ou a ponta da lanterna aqui")]
    public Transform origemDaLuz;
    
    [Tooltip("Arraste o componente de Luz (Light) da sua lanterna aqui")]
    public Light luzDaLanterna;

    [Tooltip("Qual a distância máxima que a luz queima os objetos?")]
    public float alcanceDaLuz = 15f;

    [Tooltip("Escreva a Tag exata que você criou")]
    public string tagDestrutivel = "VulneravelALuz";

    void Update()
    {
        // Só tenta destruir as coisas SE a luz estiver ligada no Unity
        if (luzDaLanterna != null && luzDaLanterna.enabled)
        {
            QueimarComLuz();
        }
    }

    void QueimarComLuz()
    {
        // Cria uma variável para guardar as informações do que o raio bater
        RaycastHit hit;

        // Lança o raio invisível da origemDaLuz, apontando para a frente (forward)
        if (Physics.Raycast(origemDaLuz.position, origemDaLuz.forward, out hit, alcanceDaLuz))
        {
            // O raio bateu em alguma coisa! Vamos checar se tem a Tag certa:
            if (hit.collider.CompareTag(tagDestrutivel))
            {
                // Se for o objeto com a Tag, destrói ele instantaneamente
                Destroy(hit.collider.gameObject);
                
                // Opcional: Aqui você pode colocar um Debug.Log ou instanciar uma fumaça!
                Debug.Log("Objeto destruído pela luz!");
            }
        }
    }

    // Desenha uma linha vermelha no Scene do Unity para você ver até onde a luz "queima"
    private void OnDrawGizmos()
    {
        if (origemDaLuz != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawRay(origemDaLuz.position, origemDaLuz.forward * alcanceDaLuz);
        }
    }
}