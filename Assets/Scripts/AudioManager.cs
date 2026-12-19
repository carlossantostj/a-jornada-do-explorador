using UnityEngine;
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    public AudioSource musica, efeitos;
    public AudioClip somMoeda, somDano, somPulo, somVitoria;
    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }
    public void TocarMoeda() => Tocar(somMoeda);
    public void TocarDano() => Tocar(somDano);
    public void TocarPulo() => Tocar(somPulo);
    public void TocarVitoria() => Tocar(somVitoria);
    void Tocar(AudioClip clip) { if (efeitos != null && clip != null) efeitos.PlayOneShot(clip); }
}
