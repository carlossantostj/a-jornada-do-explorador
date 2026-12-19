using UnityEngine;
public class MovingPlatform : MonoBehaviour
{
    public Transform pontoA, pontoB; public float velocidade = 2f; Vector3 destino;
    void Start()
    {
        if (pontoA == null || pontoB == null) { Debug.LogWarning("Defina pontoA e pontoB.", this); enabled = false; return; }
        transform.position = pontoA.position; destino = pontoB.position;
    }
    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, destino, velocidade * Time.deltaTime);
        if (Vector3.Distance(transform.position, destino) < 0.05f) destino = destino == pontoA.position ? pontoB.position : pontoA.position;
    }
    void OnCollisionEnter2D(Collision2D c) { if (c.collider.CompareTag("Player")) c.transform.SetParent(transform); }
    void OnCollisionExit2D(Collision2D c) { if (c.collider.CompareTag("Player")) c.transform.SetParent(null); }
}
