using UnityEngine;
using UnityEngine.SceneManagement;

public class CameraFollow : MonoBehaviour
{
    public Transform jogador;
    public SpriteRenderer fundo;
    public Vector3 deslocamento = new Vector3(0, 1.5f, -10);
    public float suavidade = 5f;

    private Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        if (jogador == null) return;

        bool fase3 =
            SceneManager.GetActiveScene().name == "Fase03_Castelo";

        float alvoX = jogador.position.x + deslocamento.x;

        float alvoY = fase3
            ? transform.position.y
            : jogador.position.y + deslocamento.y;

        if (fase3 && fundo != null)
        {
            float meiaLarguraCamera = cam.orthographicSize * cam.aspect;

            float limiteEsquerdo = fundo.bounds.min.x + meiaLarguraCamera;
            float limiteDireito = fundo.bounds.max.x - meiaLarguraCamera;

            alvoX = limiteEsquerdo > limiteDireito
                ? fundo.bounds.center.x
                : Mathf.Clamp(alvoX, limiteEsquerdo, limiteDireito);
        }

        Vector3 alvo = new Vector3(alvoX, alvoY, deslocamento.z);

        transform.position = Vector3.Lerp(
            transform.position,
            alvo,
            suavidade * Time.deltaTime
        );
    }
}