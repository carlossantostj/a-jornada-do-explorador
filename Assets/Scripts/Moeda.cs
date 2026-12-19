using UnityEngine;
public class Moeda : MonoBehaviour
{
    public int valor = 10; private bool coletada;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (coletada || !other.CompareTag("Player") || GameManager.Instance == null) return;
        coletada = true; GameManager.Instance.RegistrarMoeda(valor);
        if (AudioManager.Instance != null) AudioManager.Instance.TocarMoeda();
        Destroy(gameObject);
    }
}
