
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Escenas")]
    [SerializeField] private string nombreEscenaJuego = "GameScene";

    [Header("Interfaz")]
    [SerializeField] private GameObject panelOpciones;
    [SerializeField] private GameObject panelComoJugar;
    [SerializeField] private GameObject botonContinuar;
    [SerializeField] private GameObject botonPuntoControl;

    private void Start()
    {
        Time.timeScale = 1f;

        if (panelOpciones != null)
            panelOpciones.SetActive(false);

        if (panelComoJugar != null)
            panelComoJugar.SetActive(false);

        ActualizarBotones();
    }

    private void ActualizarBotones()
    {
        bool existePartida =
            GameSaveManager.Instance != null &&
            GameSaveManager.Instance.ExistePartida();

        bool existeCheckpoint =
            GameSaveManager.Instance != null &&
            GameSaveManager.Instance.ExistePuntoControl();

        if (botonContinuar != null)
            botonContinuar.SetActive(existePartida);

        if (botonPuntoControl != null)
            botonPuntoControl.SetActive(existeCheckpoint);
    }

    public void NuevaPartida()
    {
        if (GameSaveManager.Instance != null)
        {
            GameSaveManager.Instance.BorrarPartida();
            GameSaveManager.Instance.BorrarPuntoControl();
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreEscenaJuego);
    }

    public void ContinuarPartida()
    {
        if (GameSaveManager.Instance == null ||
            !GameSaveManager.Instance.ExistePartida())
            return;

        string escenaGuardada =
            GameSaveManager.Instance.saveData.currentScene;

        if (string.IsNullOrEmpty(escenaGuardada))
            escenaGuardada = nombreEscenaJuego;

        Time.timeScale = 1f;
        SceneManager.LoadScene(escenaGuardada);
    }

    public void CargarUltimoPuntoControl()
    {
        if (GameSaveManager.Instance == null)
            return;

        bool cargado =
            GameSaveManager.Instance.CargarPuntoControl();

        if (!cargado)
            return;

        string escenaGuardada =
            GameSaveManager.Instance.saveData.currentScene;

        if (string.IsNullOrEmpty(escenaGuardada))
            return;

        Time.timeScale = 1f;
        SceneManager.LoadScene(escenaGuardada);
    }

    public void AbrirOpciones()
    {
        if (panelOpciones != null)
            panelOpciones.SetActive(true);
    }

    public void CerrarOpciones()
    {
        if (panelOpciones != null)
            panelOpciones.SetActive(false);
    }

    public void AbrirComoJugar()
    {
        if (panelComoJugar != null)
            panelComoJugar.SetActive(true);
    }

    public void CerrarComoJugar()
    {
        if (panelComoJugar != null)
            panelComoJugar.SetActive(false);
    }

    public void SalirDelJuego()
    {
        Application.Quit();
        Debug.Log("Saliendo del juego...");
    }
}
