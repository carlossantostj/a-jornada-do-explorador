
using UnityEngine;

public class ArmadilhaFogo : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController jogador =
            other.GetComponentInParent<PlayerController>();

        if (jogador != null)
            jogador.ReceberDano();
    }
}
