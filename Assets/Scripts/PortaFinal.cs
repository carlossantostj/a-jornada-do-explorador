
using UnityEngine;
using UnityEngine.SceneManagement;

public class PortaFinal : MonoBehaviour
{
    private bool jogadorPerto = false;

    void Update()
    {
        if (jogadorPerto && Input.GetKeyDown(KeyCode.E))
        {
            SceneManager.LoadScene("Fase02_Caverna");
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
            GUI.Box(new Rect(Screen.width / 2 - 130, Screen.height - 100, 260, 45),
                "FASE CONCLUÍDA! Aperte E para entrar");
        }
    }
}
