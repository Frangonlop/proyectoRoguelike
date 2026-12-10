
using UnityEngine;
using System.IO;

public class GameSaveManager : MonoBehaviour
{
    public static GameSaveManager Instance;

    private string savePath;

    public GameSaveData saveData = new GameSaveData();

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

    public void GuardarPartida()
    {
        string json = JsonUtility.ToJson(saveData, true);

        File.WriteAllText(savePath, json);

        Debug.Log("Partida guardada en: " + savePath);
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

        Debug.Log("Partida cargada correctamente.");
    }

    public bool ExistePartida()
    {
        return File.Exists(savePath);
    }

    public void BorrarPartida()
    {
        if (File.Exists(savePath))
        {
            File.Delete(savePath);
        }

        saveData = new GameSaveData();

        Debug.Log("Partida eliminada.");
    }

    private void OnApplicationQuit()
    {
        GuardarPartida();
    }

    private void OnApplicationPause(bool pausado)
    {
        if (pausado)
            GuardarPartida();
    }
}
