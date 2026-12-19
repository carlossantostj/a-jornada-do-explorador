
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Configurações")]
    public int vidasIniciais = 3;

    public int pontuacao { get; private set; }
    public int moedasColetadas { get; private set; }
    public int vidas { get; private set; }
    public bool jogoEncerrado { get; private set; }

    private GUIStyle hud;
    private GUIStyle titulo;
    private GUIStyle mensagem;
    private GUIStyle botao;

    private AudioSource musica;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        musica = GetComponent<AudioSource>();
        musica.loop = true;

        if (!musica.isPlaying && musica.clip != null)
            musica.Play();

        vidas = vidasIniciais;
        Time.timeScale = 1f;
    }

    public void AdicionarPontos(int valor)
    {
        if (!jogoEncerrado && valor > 0)
            pontuacao += valor;
    }

    public void RegistrarMoeda(int valor)
    {
        if (jogoEncerrado) return;

        moedasColetadas++;
        AdicionarPontos(valor);
    }

    public void PerderVida()
    {
        if (jogoEncerrado) return;

        vidas = Mathf.Max(0, vidas - 1);

        if (vidas == 0)
        {
            jogoEncerrado = true;
            Time.timeScale = 0f;
        }
    }

    public void MorrerPorQueda()
    {
        if (jogoEncerrado) return;

        vidas = 0;
        jogoEncerrado = true;
        Time.timeScale = 0f;
    }

    public void VencerFase()
    {
        if (!jogoEncerrado)
        {
            jogoEncerrado = true;
            Time.timeScale = 0f;
        }
    }

    public void ReiniciarFase()
    {
        Time.timeScale = 1f;

        pontuacao = 0;
        moedasColetadas = 0;
        vidas = vidasIniciais;
        jogoEncerrado = false;

        SceneManager.LoadScene("Fase01_Floresta");
    }

    void OnGUI()
    {
        CriarEstilos();

        GUI.Label(
            new Rect(20, 15, 650, 40),
            $"Pontos: {pontuacao}   Moedas: {moedasColetadas}   Vidas: {vidas}",
            hud
        );

        if (!jogoEncerrado) return;

        GUI.color = new Color(0, 0, 0, 0.8f);
        GUI.DrawTexture(
            new Rect(0, 0, Screen.width, Screen.height),
            Texture2D.whiteTexture
        );
        GUI.color = Color.white;

        float largura = 440;
        float altura = 260;

        Rect painel = new Rect(
            Screen.width / 2 - largura / 2,
            Screen.height / 2 - altura / 2,
            largura,
            altura
        );

        GUI.color = new Color(0.12f, 0.10f, 0.18f, 1f);
        GUI.DrawTexture(painel, Texture2D.whiteTexture);
        GUI.color = Color.white;

        bool venceu = vidas > 0;

        GUI.Label(
            new Rect(painel.x, painel.y + 35, largura, 60),
            venceu ? "VOCÊ VENCEU!" : "FIM DE JOGO",
            titulo
        );

        GUI.Label(
            new Rect(painel.x + 20, painel.y + 105, largura - 40, 55),
            venceu
                ? "Princesa resgatada!\nA Jornada do Explorador foi concluída!"
                : "Sua jornada chegou ao fim.\nTente novamente!",
            mensagem
        );

        if (GUI.Button(
            new Rect(
                Screen.width / 2 - 110,
                painel.y + 190,
                220,
                45
            ),
            "JOGAR NOVAMENTE",
            botao
        ))
        {
            ReiniciarFase();
        }
    }

    void CriarEstilos()
    {
        if (hud != null) return;

        hud = new GUIStyle(GUI.skin.label)
        {
            fontSize = 24,
            fontStyle = FontStyle.Bold
        };
        hud.normal.textColor = Color.white;

        titulo = new GUIStyle(GUI.skin.label)
        {
            fontSize = 36,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter
        };
        titulo.normal.textColor = new Color(1f, 0.82f, 0.3f);

        mensagem = new GUIStyle(GUI.skin.label)
        {
            fontSize = 19,
            alignment = TextAnchor.MiddleCenter,
            wordWrap = true
        };
        mensagem.normal.textColor = Color.white;

        botao = new GUIStyle(GUI.skin.button)
        {
            fontSize = 17,
            fontStyle = FontStyle.Bold
        };
    }
}
