using UnityEngine;

public class DanoInimigo : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Inimigo detectou contato com: " + other.name);

        PlayerController jogador =
            other.GetComponentInParent<PlayerController>();

        if (jogador != null)
        {
            Debug.Log("PLAYER DETECTADO! Aplicando dano.");
            jogador.ReceberDano();
        }
        else
        {
            Debug.Log("PlayerController não encontrado.");
        }
    }
}