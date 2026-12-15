using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Escenas")]
    [SerializeField] private string nombreEscenaJuego = "GameScene";

    [Header("Interfaz")]
    [SerializeField] private GameObject panelOpciones;
    [SerializeField] private GameObject botonContinuar;

    private void Start()
    {
        Time.timeScale = 1f;

        if (panelOpciones != null)
            panelOpciones.SetActive(false);

        ActualizarBotonContinuar();
    }

    private void ActualizarBotonContinuar()
    {
        bool existePartida =
            GameSaveManager.Instance != null &&
            GameSaveManager.Instance.ExistePartida();

        if (botonContinuar != null)
            botonContinuar.SetActive(existePartida);
    }

    public void NuevaPartida()
    {
        if (GameSaveManager.Instance != null)
            GameSaveManager.Instance.BorrarPartida();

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

    public void SalirDelJuego()
    {
        Application.Quit();
        Debug.Log("Saliendo del juego...");
    }
}