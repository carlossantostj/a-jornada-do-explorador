
using UnityEngine;

public class InimigoCombate : MonoBehaviour
{
    public int vida = 3;

    [Header("Resgate da princesa")]
    public GameObject princesaLivre;
    public GameObject princesaPresa;

    public void ReceberDano()
    {
        vida--;

        if (vida <= 0)
        {
            if (princesaLivre != null)
                princesaLivre.SetActive(true);

            if (princesaPresa != null)
                princesaPresa.SetActive(false);

            Destroy(gameObject);
        }
    }
}
