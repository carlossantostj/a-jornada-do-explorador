using UnityEngine;
public class Checkpoint : MonoBehaviour
{
    public Transform pontoRetorno; bool ativado;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (ativado || !other.CompareTag("Player")) return;
        PlayerController p = other.GetComponent<PlayerController>(); if (p == null) return;
        p.DefinirCheckpoint(pontoRetorno != null ? pontoRetorno.position : transform.position);
        ativado = true; Debug.Log("Checkpoint ativado!");
    }
}
