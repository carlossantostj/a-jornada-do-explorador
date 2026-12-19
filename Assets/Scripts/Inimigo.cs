
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Inimigo : MonoBehaviour
{
    public float velocidade = 2f;
    public float distanciaPatrulha = 3f;

    private Rigidbody2D rb;
    private Vector2 inicio;
    private int direcao = 1;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        inicio = transform.position;
        rb.gravityScale = 0;
        rb.freezeRotation = true;
    }

    void FixedUpdate()
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.jogoEncerrado)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        float dx = transform.position.x - inicio.x;

        if (dx >= distanciaPatrulha)
            direcao = -1;
        else if (dx <= -distanciaPatrulha)
            direcao = 1;

        rb.linearVelocity =
            new Vector2(direcao * velocidade, rb.linearVelocity.y);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController jogador =
            other.GetComponentInParent<PlayerController>();

        if (jogador != null)
            jogador.ReceberDano();
    }
}
