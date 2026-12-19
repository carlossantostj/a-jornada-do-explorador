
using UnityEngine;

public class BolaDeFogo : MonoBehaviour
{
    public float velocidade = 12f;
    public float tempoVida = 3f;

    private float direcao = 1f;

    public void ConfigurarDirecao(float sentido)
    {
        direcao = sentido;
        Destroy(gameObject, tempoVida);
    }

    void Update()
    {
        transform.Translate(
            Vector3.right * direcao * velocidade * Time.deltaTime
        );
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        InimigoCombate combate =
            other.GetComponentInParent<InimigoCombate>();

        if (combate != null)
        {
            combate.ReceberDano();
            Destroy(gameObject);
        }
    }
}
