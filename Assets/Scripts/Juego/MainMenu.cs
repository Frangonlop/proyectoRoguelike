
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

        if (botonContinuar != null)
        {
            botonContinuar.SetActive(
                GameSaveManager.Instance != null &&
                GameSaveManager.Instance.ExistePartida()
            );
        }
    }

    public void NuevaPartida()
    {
        if (GameSaveManager.Instance != null)
        {
            GameSaveManager.Instance.BorrarPartida();
        }

        SceneManager.LoadScene(nombreEscenaJuego);
    }

    public void ContinuarPartida()
    {
        if (GameSaveManager.Instance != null &&
            GameSaveManager.Instance.ExistePartida())
        {
            SceneManager.LoadScene(nombreEscenaJuego);
        }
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
