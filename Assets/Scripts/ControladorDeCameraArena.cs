using UnityEngine;

public class ControladorDeCameraArena : MonoBehaviour
{
    [Header("Alvos da Câmera")]
    public Transform alvoJogador;   
    public Transform centroDaArena; 

    [Header("Configurações de Movimento")]
    public float velocidadeSuavizacao = 5f; 
    public bool cameraTravadaNoChefe = false; 

    [Header("Ajuste de Altura (Offset)")]
    [Tooltip("Levanta (+) ou abaixa (-) a câmera quando segue o jogador")]
    public float alturaExtraJogador = 3f; 
    [Tooltip("Levanta (+) ou abaixa (-) a câmera quando está travada na Arena")]
    public float alturaExtraArena = 0f; 

    [Header("Configurações de Zoom (Field of View)")]
    public float zoomNoJogador = 22f; // Mantive 22 pois é o valor do seu Inspector
    public float zoomNaArena = 35f;   // Valor maior para afastar a câmera na hora do chefe
    
    private Camera minhaCamera;

    void Start()
    {
        minhaCamera = GetComponent<Camera>();
        AplicarZoom(zoomNoJogador);
    }

    void Update()
    {
        // GATILHO DE TESTE: Pressione a tecla C para testar o travamento na arena
        if (Input.GetKeyDown(KeyCode.C))
        {
            TravarCamera();
        }
    }

    void LateUpdate()
    {
        // 1. TRANSIÇÃO SUAVE DO ZOOM
        float zoomAlvo = cameraTravadaNoChefe ? zoomNaArena : zoomNoJogador;
        
        if (minhaCamera.orthographic)
        {
            minhaCamera.orthographicSize = Mathf.Lerp(minhaCamera.orthographicSize, zoomAlvo, velocidadeSuavizacao * Time.deltaTime);
        }
        else
        {
            // Transição para câmeras em Perspective (como a sua)
            minhaCamera.fieldOfView = Mathf.Lerp(minhaCamera.fieldOfView, zoomAlvo, velocidadeSuavizacao * Time.deltaTime);
        }

        // 2. TRANSIÇÃO SUAVE DA POSIÇÃO (COM AJUSTE DE ALTURA)
        if (cameraTravadaNoChefe && centroDaArena != null)
        {
            // Soma a 'alturaExtraArena' no eixo Y
            Vector3 posicaoAlvo = new Vector3(centroDaArena.position.x, centroDaArena.position.y + alturaExtraArena, transform.position.z);
            transform.position = Vector3.Lerp(transform.position, posicaoAlvo, velocidadeSuavizacao * Time.deltaTime);
        }
        else if (!cameraTravadaNoChefe && alvoJogador != null)
        {
            // Soma a 'alturaExtraJogador' no eixo Y
            Vector3 posicaoJogador = new Vector3(alvoJogador.position.x, alvoJogador.position.y + alturaExtraJogador, transform.position.z);
            transform.position = Vector3.Lerp(transform.position, posicaoJogador, velocidadeSuavizacao * Time.deltaTime);
        }
    }

    public void TravarCamera()
    {
        cameraTravadaNoChefe = true;
        Debug.Log(">>> Câmera travada! Expandindo a zona de visão para a arena.");
    }

    private void AplicarZoom(float valorZoom)
    {
        if (minhaCamera.orthographic)
            minhaCamera.orthographicSize = valorZoom;
        else
            minhaCamera.fieldOfView = valorZoom;
    }
}