
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public class GameSaveManager : MonoBehaviour
{
    public static GameSaveManager Instance;

    private string savePath;
    private string checkpointPath;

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

        checkpointPath = Path.Combine(
            Application.persistentDataPath,
            "checkpoint.json"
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
        GameObject objetoJugador =
            GameObject.FindGameObjectWithTag("Player");

        if (objetoJugador == null)
            return;

        Transform jugador = objetoJugador.transform;

        string escenaActual =
            SceneManager.GetActiveScene().name;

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
    }

    public void GuardarEstadoJugador(Transform jugador)
    {
        if (jugador == null)
            return;

        saveData.currentScene =
            SceneManager.GetActiveScene().name;

        saveData.playerPositionX = jugador.position.x;
        saveData.playerPositionY = jugador.position.y;

        GuardarPartida();
    }

    // CREAR PUNTO DE CONTROL
    public void CrearPuntoControl(
        Transform jugador,
        PlayerHealth salud,
        PlayerCoins monedas,
        SwordHitbox espada)
    {
        if (jugador == null)
            return;

        GameSaveData checkpoint = JsonUtility.FromJson<GameSaveData>(
            JsonUtility.ToJson(saveData)
        );

        checkpoint.currentScene =
            SceneManager.GetActiveScene().name;

        checkpoint.playerPositionX = jugador.position.x;
        checkpoint.playerPositionY = jugador.position.y;

        if (salud != null)
        {
            checkpoint.maxHealth = salud.VidaMaxima;
            checkpoint.currentHealth = salud.VidaActual;
        }

        if (monedas != null)
            checkpoint.coins = monedas.Coins;

        if (espada != null)
            checkpoint.swordDamage = espada.Dano;

        string json = JsonUtility.ToJson(checkpoint, true);

        File.WriteAllText(checkpointPath, json);

        Debug.Log(
            "Punto de control creado en: " +
            checkpoint.currentScene
        );
    }

    // COMPROBAR SI EXISTE UN PUNTO DE CONTROL
    public bool ExistePuntoControl()
    {
        return File.Exists(checkpointPath);
    }

    // CARGAR PUNTO DE CONTROL
    public bool CargarPuntoControl()
    {
        if (!ExistePuntoControl())
        {
            Debug.Log("No existe ningún punto de control.");
            return false;
        }

        string json = File.ReadAllText(checkpointPath);

        GameSaveData checkpoint =
            JsonUtility.FromJson<GameSaveData>(json);

        if (checkpoint == null ||
            string.IsNullOrEmpty(checkpoint.currentScene))
        {
            Debug.LogWarning("El punto de control no es válido.");
            return false;
        }

        saveData = checkpoint;

        GuardarPartida();

        Debug.Log("Punto de control recuperado correctamente.");

        return true;
    }

    public void BorrarPuntoControl()
    {
        if (File.Exists(checkpointPath))
            File.Delete(checkpointPath);

        Debug.Log("Punto de control eliminado.");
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

    // BORRAR SOLO LA PARTIDA NORMAL
    public void BorrarPartida()
    {
        if (File.Exists(savePath))
            File.Delete(savePath);

        saveData = new GameSaveData();

        Debug.Log("Partida normal eliminada.");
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
