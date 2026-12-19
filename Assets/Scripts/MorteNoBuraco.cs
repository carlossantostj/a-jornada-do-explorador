using UnityEngine;

public class MorteNoBuraco : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController jogador =
            other.GetComponentInParent<PlayerController>();

        if (jogador != null && GameManager.Instance != null)
        {
            GameManager.Instance.MorrerPorQueda();
        }
    }
}