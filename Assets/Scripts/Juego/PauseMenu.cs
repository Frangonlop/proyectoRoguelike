
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Header("Interfaz")]
    [SerializeField] private GameObject panelPausa;

    [Header("Jugador")]
    [SerializeField] private Transform jugador;

    private bool estaPausado = false;
    private float escalaTiempoAnterior = 1f;

    [SerializeField] private MerchantInteraction merchant;

    private void Start()
    {
        if (panelPausa != null)
            panelPausa.SetActive(false);
    }

    private void Update()
    {
        if (merchant != null && merchant.InterfazAbierta)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (estaPausado)
                Reanudar();
            else
                Pausar();
        }
    }

    public void Pausar()
    {
        if (panelPausa == null) return;

        escalaTiempoAnterior = Time.timeScale;
        estaPausado = true;

        panelPausa.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Reanudar()
    {
        estaPausado = false;

        if (panelPausa != null)
            panelPausa.SetActive(false);

        Time.timeScale = escalaTiempoAnterior;
    }

    public void VolverAlMenu()
    {
        if (GameSaveManager.Instance != null && jugador != null)
        {
            GameSaveManager.Instance.GuardarEstadoJugador(jugador);
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void SalirDelJuego()
    {
        if (GameSaveManager.Instance != null && jugador != null)
        {
            GameSaveManager.Instance.GuardarEstadoJugador(jugador);
        }

        Time.timeScale = 1f;
        Application.Quit();
    }
}
