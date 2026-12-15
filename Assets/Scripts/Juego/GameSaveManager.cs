using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public class GameSaveManager : MonoBehaviour
{
    public static GameSaveManager Instance;

    private string savePath;

    public GameSaveData saveData = new GameSaveData();

    [Header("Autoguardado")]
    [SerializeField] private float intervaloAutoguardado = 2f;

    private float temporizadorAutoguardado;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        savePath = Path.Combine(
            Application.persistentDataPath,
            "savegame.json"
        );

        CargarPartida();
    }

    private void Update()
    {
        temporizadorAutoguardado += Time.unscaledDeltaTime;

        if (temporizadorAutoguardado >= intervaloAutoguardado)
        {
            temporizadorAutoguardado = 0f;
            AutoguardarEstadoJugador();
        }
    }

    private void AutoguardarEstadoJugador()
    {
        GameObject objetoJugador = GameObject.FindGameObjectWithTag("Player");

        if (objetoJugador == null)
            return;

        Transform jugador = objetoJugador.transform;

        string escenaActual = SceneManager.GetActiveScene().name;

        bool haCambiado =
            saveData.currentScene != escenaActual ||
            !Mathf.Approximately(saveData.playerPositionX, jugador.position.x) ||
            !Mathf.Approximately(saveData.playerPositionY, jugador.position.y);

        if (!haCambiado)
            return;

        saveData.currentScene = escenaActual;
        saveData.playerPositionX = jugador.position.x;
        saveData.playerPositionY = jugador.position.y;

        GuardarPartida();
    }

    public void GuardarPartida()
    {
        string json = JsonUtility.ToJson(saveData, true);
        File.WriteAllText(savePath, json);

        Debug.Log("Partida guardada en: " + savePath);
    }

    public void GuardarEstadoJugador(Transform jugador)
    {
        if (jugador == null)
            return;

        saveData.currentScene = SceneManager.GetActiveScene().name;
        saveData.playerPositionX = jugador.position.x;
        saveData.playerPositionY = jugador.position.y;

        GuardarPartida();

        Debug.Log("Escena guardada: " + saveData.currentScene);
        Debug.Log("Posición guardada: " + jugador.position);
    }

    public void CargarPartida()
    {
        if (!File.Exists(savePath))
        {
            Debug.Log("No existe ninguna partida guardada.");
            saveData = new GameSaveData();
            return;
        }

        string json = File.ReadAllText(savePath);
        saveData = JsonUtility.FromJson<GameSaveData>(json);

        if (saveData == null)
            saveData = new GameSaveData();

        Debug.Log("Partida cargada correctamente.");
    }

    public bool ExistePartida()
    {
        return File.Exists(savePath);
    }

    public void BorrarPartida()
    {
        if (File.Exists(savePath))
            File.Delete(savePath);

        saveData = new GameSaveData();

        Debug.Log("Partida eliminada.");
    }

    private void OnApplicationQuit()
    {
        AutoguardarEstadoJugador();
        GuardarPartida();
    }

    private void OnApplicationPause(bool pausado)
    {
        if (pausado)
        {
            AutoguardarEstadoJugador();
            GuardarPartida();
        }
    }
}