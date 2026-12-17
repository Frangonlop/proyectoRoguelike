
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [Header("Musica")]
    [SerializeField] private AudioSource audioSource;

    [Header("Pistas musicales")]
    [SerializeField] private AudioClip musicaMenu;
    [SerializeField] private AudioClip musicaMapa;
    [SerializeField] private AudioClip musicaTienda;
    [SerializeField] private AudioClip musicaJefe;
    [SerializeField] private AudioClip musicaGameOver;

    [Header("Transiciones")]
    [SerializeField] private float duracionFade = 1f;

    private Coroutine transicionMusica;
    private AudioClip musicaActual;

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

        SceneManager.sceneLoaded += AlCargarEscena;
    }

    private void Start()
    {
        CambiarMusicaSegunEscena();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= AlCargarEscena;
            Instance = null;
        }
    }

    private void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        CambiarMusicaSegunEscena();
    }

    private void CambiarMusicaSegunEscena()
    {
        string nombreEscena = SceneManager.GetActiveScene().name;

        if (nombreEscena == "MainMenu")
        {
            ReproducirMusica(musicaMenu);
        }
        else if (nombreEscena == "Shop")
        {
            ReproducirMusica(musicaTienda);
        }
        else if (nombreEscena == "Bossfight")
        {
            ReproducirMusicaJefe();
        }
        else
        {
            ReproducirMusica(musicaMapa);
        }
    }

    public void ReproducirMusicaTienda()
    {
        ReproducirMusica(musicaTienda);
    }

    public void ReproducirMusicaMapa()
    {
        ReproducirMusica(musicaMapa);
    }

    public void ReproducirMusicaJefe()
    {
        ReproducirMusica(musicaJefe);
    }

    public void ReproducirMusicaGameOver()
    {
        ReproducirMusica(musicaGameOver);
    }

    private void ReproducirMusica(AudioClip nuevaMusica)
    {
        if (audioSource == null || nuevaMusica == null)
            return;

        if (musicaActual == nuevaMusica && audioSource.isPlaying)
            return;

        musicaActual = nuevaMusica;

        if (transicionMusica != null)
            StopCoroutine(transicionMusica);

        transicionMusica = StartCoroutine(
            CambiarMusicaSuavemente(nuevaMusica)
        );
    }

    private IEnumerator CambiarMusicaSuavemente(AudioClip nuevaMusica)
    {
        float volumenInicial = audioSource.volume;

        while (audioSource.volume > 0.01f)
        {
            audioSource.volume = Mathf.MoveTowards(
                audioSource.volume,
                0f,
                Time.unscaledDeltaTime / duracionFade
            );

            yield return null;
        }

        audioSource.Stop();
        audioSource.clip = nuevaMusica;
        audioSource.loop = true;
        audioSource.Play();

        while (audioSource.volume < volumenInicial)
        {
            audioSource.volume = Mathf.MoveTowards(
                audioSource.volume,
                volumenInicial,
                Time.unscaledDeltaTime / duracionFade
            );

            yield return null;
        }

        audioSource.volume = volumenInicial;
        transicionMusica = null;
    }
}
