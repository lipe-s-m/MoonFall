using UnityEngine;

public class ControleCameraInteracao : MonoBehaviour
{
    [Tooltip("Arraste o GameObject da Camera_Porta aqui")]
    public GameObject objetoCameraPorta;

    // Chame esta função quando o jogador interagir
    public void IniciarInteracao()
    {
        objetoCameraPorta.SetActive(true);
    }

    // Chame esta função quando a interação terminar
    public void FinalizarInteracao()
    {
        objetoCameraPorta.SetActive(false);
    }
}