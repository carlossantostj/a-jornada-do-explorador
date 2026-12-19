using UnityEngine;
public class ItemColetavel : MonoBehaviour
{
    public int pontos = 25; public string nomeItem = "Item especial"; bool coletado;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (coletado || !other.CompareTag("Player") || GameManager.Instance == null) return;
        coletado = true; GameManager.Instance.AdicionarPontos(pontos);
        Debug.Log("Coletado: " + nomeItem); Destroy(gameObject);
    }
}
