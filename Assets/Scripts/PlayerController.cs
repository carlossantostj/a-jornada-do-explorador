
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator), typeof(SpriteRenderer))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimento")]
    public float velocidade = 5f;
    public float velocidadeCorrida = 9f;
    public float forcaPulo = 9f;
    public float forcaPuloFase3 = 12f;

    [Header("Escalada")]
    public float velocidadeEscalada = 4f;

    [Header("Ataque")]
    public GameObject prefabBolaDeFogo;
    public Transform pontoDisparo;
    public float intervaloDisparo = 0.5f;

    [Header("Dano")]
    public float tempoInvulneravel = 1.5f;

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer visual;

    private bool noChao;
    private bool invulneravel;
    private bool dentroEscada;
    private bool escalando;

    private float gravidadeOriginal;
    private float proximoDisparo;
    private Vector3 checkpoint;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        visual = GetComponent<SpriteRenderer>();

        gravidadeOriginal = rb.gravityScale;
        checkpoint = transform.position;

        if (SceneManager.GetActiveScene().name == "Fase03_Castelo")
        {
            forcaPulo = forcaPuloFase3;
        }
    }

    void Update()
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.jogoEncerrado)
        {
            rb.linearVelocity = Vector2.zero;
            anim.SetBool("isWalking", false);
            anim.SetBool("isRunning", false);
            PararEscalada();
            return;
        }

        float eixo = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        if (dentroEscada && Mathf.Abs(vertical) > 0.01f)
        {
            escalando = true;
        }

        if (escalando)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = new Vector2(
                0f,
                vertical * velocidadeEscalada
            );

            anim.SetBool("isWalking", false);
            anim.SetBool("isRunning", false);

            if (Input.GetKeyDown(KeyCode.Space))
                PararEscalada();

            return;
        }

        bool correndo =
            Input.GetKey(KeyCode.LeftShift) ||
            Input.GetKey(KeyCode.RightShift);

        bool movimentando = Mathf.Abs(eixo) > 0.01f;

        float velocidadeAtual = correndo
            ? velocidadeCorrida
            : velocidade;

        rb.linearVelocity = new Vector2(
            eixo * velocidadeAtual,
            rb.linearVelocity.y
        );

        if (eixo > 0.01f)
            visual.flipX = false;
        else if (eixo < -0.01f)
            visual.flipX = true;

        anim.SetBool("isWalking", movimentando && !correndo);
        anim.SetBool("isRunning", movimentando && correndo);

        if (Input.GetKeyDown(KeyCode.Space) && noChao)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                forcaPulo
            );

            noChao = false;
        }

        if (Input.GetKeyDown(KeyCode.F))
            Atacar();
    }

    void Atacar()
    {
        if (Time.time < proximoDisparo)
            return;

        if (prefabBolaDeFogo == null || pontoDisparo == null)
            return;

        proximoDisparo = Time.time + intervaloDisparo;

        anim.SetTrigger("Atacar");

        float direcao = visual.flipX ? -1f : 1f;

        GameObject bola = Instantiate(
            prefabBolaDeFogo,
            pontoDisparo.position,
            Quaternion.identity
        );

        BolaDeFogo scriptBola = bola.GetComponent<BolaDeFogo>();

        if (scriptBola != null)
            scriptBola.ConfigurarDirecao(direcao);
    }

    void PararEscalada()
    {
        escalando = false;
        rb.gravityScale = gravidadeOriginal;
    }

    public void ReceberDano()
    {
        Debug.Log("ReceberDano chamado. Invulneravel: " + invulneravel);

        if (invulneravel)
        {
            Debug.Log("Dano bloqueado: jogador invulneravel.");
            return;
        }

        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager.Instance está NULL!");
            return;
        }

        Debug.Log("GameManager encontrado. Jogo encerrado: " +
                  GameManager.Instance.jogoEncerrado);

        if (GameManager.Instance.jogoEncerrado)
            return;

        GameManager.Instance.PerderVida();

        StartCoroutine(Invulnerabilidade());
    }

    IEnumerator Invulnerabilidade()
    {
        invulneravel = true;
        float t = 0f;

        while (t < tempoInvulneravel)
        {
            visual.enabled = !visual.enabled;
            yield return new WaitForSeconds(0.12f);
            t += 0.12f;
        }

        visual.enabled = true;
        invulneravel = false;
    }

    public void DefinirCheckpoint(Vector3 pos)
    {
        checkpoint = pos;
    }

    public void RetornarAoCheckpoint()
    {
        PararEscalada();
        rb.linearVelocity = Vector2.zero;
        transform.position = checkpoint;
    }

    void OnCollisionEnter2D(Collision2D c)
    {
        if (c.collider.CompareTag("Ground"))
            noChao = true;
    }

    void OnCollisionStay2D(Collision2D c)
    {
        if (c.collider.CompareTag("Ground"))
            noChao = true;
    }

    void OnCollisionExit2D(Collision2D c)
    {
        if (c.collider.CompareTag("Ground"))
            noChao = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "Area_Escada")
            dentroEscada = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.name == "Area_Escada")
        {
            dentroEscada = false;
            PararEscalada();
        }
    }
}
