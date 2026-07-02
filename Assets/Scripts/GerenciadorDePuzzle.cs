using UnityEngine;

public class GerenciadorDePuzzle : MonoBehaviour
{
    [Header("Os 3 Itens de Luz")]
    public GameObject[] objetosVulneraveis;

    [Header("O Grande Final")]
    public GameObject objetoFinal;

    private bool puzzleResolvido = false;

    void Update()
    {
        if (puzzleResolvido) return;

        // Vamos contar quantos já sumiram da tela
        int contadorDeDestruidos = 0;

        foreach (GameObject obj in objetosVulneraveis)
        {
            if (obj == null) 
            {
                contadorDeDestruidos++;
            }
        }

        // Se a quantidade de destruídos for igual ao tamanho da lista (ex: 3 de 3)
        if (contadorDeDestruidos == objetosVulneraveis.Length)
        {
            Debug.Log("X9: Os 3 itens sumiram! Destruindo a barreira final INSTANTANEAMENTE!");

            // Destrói o objeto final na mesma hora
            if (objetoFinal != null)
            {
                Destroy(objetoFinal);
            }

            puzzleResolvido = true;
        }
    }
}