
using UnityEngine;

public class Cristal : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController jogador =
            other.GetComponentInParent<PlayerController>();

        if (jogador == null)
            return;

        if (GameManager.Instance == null)
            return;

        GameManager.Instance.AdicionarPontos(20);

        Destroy(gameObject);
    }
}
