
using UnityEngine;
using UnityEngine.SceneManagement;

public class PortalFase : MonoBehaviour
{
    private bool jogadorPerto;

    public string proximaFase = "Fase03_Castelo";

    void Update()
    {
        if (jogadorPerto && Input.GetKeyDown(KeyCode.E))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(proximaFase);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() != null)
        {
            jogadorPerto = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() != null)
        {
            jogadorPerto = false;
        }
    }

    void OnGUI()
    {
        if (jogadorPerto)
        {
            GUI.Label(
                new Rect(Screen.width / 2 - 100, Screen.height - 100, 250, 40),
                "Pressione E para entrar no portal"
            );
        }
    }
}
