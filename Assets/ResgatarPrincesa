
using UnityEngine;
using UnityEngine.SceneManagement;

public class ResgatarPrincesa : MonoBehaviour
{
    private bool jogadorPerto;

    void Update()
    {
        if (jogadorPerto && Input.GetKeyDown(KeyCode.E))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("FimJogo");
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() != null)
            jogadorPerto = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() != null)
            jogadorPerto = false;
    }

    void OnGUI()
    {
        if (jogadorPerto)
        {
            GUI.Label(
                new Rect(Screen.width / 2 - 150, Screen.height - 100, 350, 40),
                "Pressione E para resgatar a princesa!"
            );
        }
    }
}
