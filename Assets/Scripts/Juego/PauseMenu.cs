
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Header("Interfaz")]
    [SerializeField] private GameObject panelPausa;

    [Header("Jugador")]
    [SerializeField] private Transform jugador;

    [Header("Comerciante")]
    [SerializeField] private MerchantInteraction merchant;

    [Header("Input")]
    [SerializeField] private string nombreAccionPausa = "Pause";
    [SerializeField] private string nombreAccionVolver = "Back";

    private bool estaPausado = false;
    private float escalaTiempoAnterior = 1f;

    private PlayerInput playerInput;
    private InputAction accionPausa;
    private InputAction accionVolver;

    private void Awake()
    {
        playerInput = FindFirstObjectByType<PlayerInput>();

        if (playerInput != null)
        {
            accionPausa = playerInput.actions.FindAction(
                nombreAccionPausa, false
            );

            accionVolver = playerInput.actions.FindAction(
                nombreAccionVolver, false
            );
        }
    }

    private void OnEnable()
    {
        if (accionPausa != null)
            accionPausa.performed += OnPausaPerformed;

        if (accionVolver != null)
            accionVolver.performed += OnVolverPerformed;
    }

    private void OnDisable()
    {
        if (accionPausa != null)
            accionPausa.performed -= OnPausaPerformed;

        if (accionVolver != null)
            accionVolver.performed -= OnVolverPerformed;
    }

    private void Start()
    {
        if (panelPausa != null)
            panelPausa.SetActive(false);

        if (accionPausa == null)
            Debug.LogError("No se ha encontrado la acción Pause.");

        if (accionVolver == null)
            Debug.LogError("No se ha encontrado la acción Back.");
    }

    private void OnPausaPerformed(InputAction.CallbackContext context)
    {
        if (merchant != null && merchant.InterfazAbierta)
            return;

        if (estaPausado)
            Reanudar();
        else
            Pausar();
    }

    private void OnVolverPerformed(InputAction.CallbackContext context)
    {
        if (merchant != null && merchant.InterfazAbierta)
            return;

        if (estaPausado)
            Reanudar();
    }

    public void Pausar()
    {
        if (panelPausa == null || estaPausado)
            return;

        escalaTiempoAnterior = Time.timeScale;
        estaPausado = true;

        panelPausa.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Reanudar()
    {
        if (!estaPausado)
            return;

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
