
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MorcegoController : MonoBehaviour
{
    [Header("Movimento")]
    public float velocidade = 2f;
    public float distanciaHorizontal = 3f;
    public float distanciaVertical = 0.8f;

    private Rigidbody2D rb;
    private Vector2 inicio;
    private int direcao = 1;
    private Animator anim;
    private SpriteRenderer visual;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        visual = GetComponent<SpriteRenderer>();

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

        if (dx >= distanciaHorizontal)
            direcao = -1;
        else if (dx <= -distanciaHorizontal)
            direcao = 1;

        float y = inicio.y +
            Mathf.Sin(Time.time * 2f) * distanciaVertical;

        rb.linearVelocity = new Vector2(
            direcao * velocidade,
            (y - transform.position.y) * 5f
        );

        if (visual != null)
            visual.flipX = direcao < 0;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController jogador =
            other.GetComponentInParent<PlayerController>();

        if (jogador != null)
            jogador.ReceberDano();
    }
}
