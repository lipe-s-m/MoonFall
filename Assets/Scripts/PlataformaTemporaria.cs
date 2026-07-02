using UnityEngine;

public class PlataformaTemporaria : MonoBehaviour
{
    [Tooltip("Velocidade de movimento da plataforma. Valores positivos movem para um lado, negativos para o outro.")]
    public float velocidade = 5f;

    [Tooltip("Tempo em segundos antes da plataforma sumir.")]
    public float tempoDeVida = 3f;

    void Start()
    {
        // A função Destroy tem um "segredo": se você passar um número como segundo parâmetro, 
        // ela espera esse tempo em segundos antes de destruir o objeto.
        Destroy(gameObject, tempoDeVida);
    }

    void Update()
    {
        // Move a plataforma no eixo X (direita) constantemente.
        // Se quiser que mova para cima, troque Vector3.right por Vector3.up.
        // Multiplicamos por Time.deltaTime para garantir que o movimento seja suave, independente do FPS.
        transform.Translate(Vector3.right * velocidade * Time.deltaTime);
    }
}