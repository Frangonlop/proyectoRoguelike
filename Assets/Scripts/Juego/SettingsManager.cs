
using UnityEngine;
using UnityEngine.Audio;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance;

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;

    private const string MUSIC_KEY = "MusicVolume";
    private const string SFX_KEY = "SFXVolume";
    private const string RECORD_KEY = "HistoricalEnemyRecord";

    public float MusicVolume { get; private set; }
    public float SFXVolume { get; private set; }
    public int HistoricalEnemyRecord { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        MusicVolume = PlayerPrefs.GetFloat(MUSIC_KEY, 1f);
        SFXVolume = PlayerPrefs.GetFloat(SFX_KEY, 1f);
        HistoricalEnemyRecord = PlayerPrefs.GetInt(RECORD_KEY, 0);

        AplicarVolumenes();
    }

    public void SetMusicVolume(float volume)
    {
        MusicVolume = Mathf.Clamp01(volume);

        PlayerPrefs.SetFloat(MUSIC_KEY, MusicVolume);
        PlayerPrefs.Save();

        AplicarVolumenes();
    }

    public void SetSFXVolume(float volume)
    {
        SFXVolume = Mathf.Clamp01(volume);

        PlayerPrefs.SetFloat(SFX_KEY, SFXVolume);
        PlayerPrefs.Save();

        AplicarVolumenes();
    }

    private void AplicarVolumenes()
    {
        if (audioMixer == null)
            return;

        float volumenMusica = Mathf.Log10(
            Mathf.Max(MusicVolume, 0.0001f)
        ) * 20f;

        float volumenSFX = Mathf.Log10(
            Mathf.Max(SFXVolume, 0.0001f)
        ) * 20f;

        audioMixer.SetFloat("MusicVolume", volumenMusica);
        audioMixer.SetFloat("SFXVolume", volumenSFX);
    }

    public void UpdateHistoricalRecord(int enemigosDerrotados)
    {
        if (enemigosDerrotados <= HistoricalEnemyRecord)
            return;

        HistoricalEnemyRecord = enemigosDerrotados;

        PlayerPrefs.SetInt(RECORD_KEY, HistoricalEnemyRecord);
        PlayerPrefs.Save();

        Debug.Log("¡Nuevo récord histórico: " +
                  HistoricalEnemyRecord + " enemigos!");
    }
}
