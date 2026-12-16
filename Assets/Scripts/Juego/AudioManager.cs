using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Source")]
    [SerializeField] private AudioSource audioSource;

    [Header("Combate")]
    [SerializeField] private AudioClip golpeEspada;
    [SerializeField] private AudioClip impactoEspada;
    [SerializeField] private AudioClip dash;
    [SerializeField] private AudioClip parry;

    [Header("Movimiento")]
    [SerializeField] private AudioClip pasos;

    [Header("Jugador")]
    [SerializeField] private AudioClip gameOver;
    [SerializeField] private AudioClip sonidoDanoJugador;

    [Header("Interfaz")]
    [SerializeField] private AudioClip sonidoBoton;
    [SerializeField] private AudioClip comprarMejora;

    [Header("Objetos")]
    [SerializeField] private AudioClip recogerMoneda;
    [SerializeField] private AudioClip recogerPocion;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    private void ReproducirSonido(AudioClip sonido)
    {
        if (audioSource == null || sonido == null)
            return;

        audioSource.PlayOneShot(sonido);
    }

    public void ReproducirGolpeEspada()
    {
        ReproducirSonido(golpeEspada);
    }

    public void ReproducirImpactoEspada()
    {
        ReproducirSonido(impactoEspada);
    }

    public void ReproducirDash()
    {
        ReproducirSonido(dash);
    }

    public void ReproducirParry()
    {
        ReproducirSonido(parry);
    }

    public void ReproducirPasos()
    {
        ReproducirSonido(pasos);
    }

    public void ReproducirGameOver()
    {
        ReproducirSonido(gameOver);
    }

    public void ReproducirSonidoBoton()
    {
        ReproducirSonido(sonidoBoton);
    }

    public void ReproducirCompra()
    {
        ReproducirSonido(comprarMejora);
    }

    public void ReproducirMoneda()
    {
        ReproducirSonido(recogerMoneda);
    }

    public void ReproducirPocion()
    {
        ReproducirSonido(recogerPocion);
    }

    public void ReproducirDanoJugador()
    {
        if (sonidoDanoJugador != null && audioSource != null)
            audioSource.PlayOneShot(sonidoDanoJugador);
    }
}