
using UnityEngine;
using UnityEngine.InputSystem;

public class MerchantInteraction : MonoBehaviour
{
    [Header("Interfaz")]
    [SerializeField] private GameObject textoInteraccion;
    [SerializeField] private GameObject panelDialogo;
    [SerializeField] private GameObject panelTienda;

    [Header("Input")]
    [SerializeField] private string nombreAccionInteraccion = "Interaction";
    [SerializeField] private string nombreAccionVolver = "Back";

    private bool jugadorCerca = false;
    private bool dialogoAbierto = false;
    private bool tiendaAbierta = false;

    public bool InterfazAbierta => dialogoAbierto || tiendaAbierta;

    private float escalaTiempoAnterior = 1f;

    private PlayerInput playerInput;
    private InputAction accionInteraccion;
    private InputAction accionVolver;

    private void Awake()
    {
        playerInput = FindFirstObjectByType<PlayerInput>();

        if (playerInput != null)
        {
            accionInteraccion = playerInput.actions.FindAction(
                nombreAccionInteraccion, false
            );

            accionVolver = playerInput.actions.FindAction(
                nombreAccionVolver, false
            );
        }
    }

    private void OnEnable()
    {
        if (accionInteraccion != null)
            accionInteraccion.performed += OnInteraccionPerformed;

        if (accionVolver != null)
            accionVolver.performed += OnVolverPerformed;
    }

    private void OnDisable()
    {
        if (accionInteraccion != null)
            accionInteraccion.performed -= OnInteraccionPerformed;

        if (accionVolver != null)
            accionVolver.performed -= OnVolverPerformed;
    }

    private void Start()
    {
        if (textoInteraccion != null)
            textoInteraccion.SetActive(false);

        if (panelDialogo != null)
            panelDialogo.SetActive(false);

        if (panelTienda != null)
            panelTienda.SetActive(false);

        if (accionInteraccion == null)
            Debug.LogError("No se ha encontrado la acción Interaction.");

        if (accionVolver == null)
            Debug.LogError("No se ha encontrado la acción Back.");
    }

    private void OnInteraccionPerformed(InputAction.CallbackContext context)
    {
        if (!jugadorCerca || dialogoAbierto || tiendaAbierta)
            return;

        AbrirDialogo();
    }

    private void OnVolverPerformed(InputAction.CallbackContext context)
    {
        if (tiendaAbierta)
            CerrarTienda();
        else if (dialogoAbierto)
            CerrarDialogo();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        jugadorCerca = true;

        if (!dialogoAbierto && !tiendaAbierta &&
            textoInteraccion != null)
        {
            textoInteraccion.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        jugadorCerca = false;

        if (textoInteraccion != null)
            textoInteraccion.SetActive(false);

        if (dialogoAbierto)
            CerrarDialogo();
    }

    private void PausarJuego()
    {
        escalaTiempoAnterior = Time.timeScale;
        Time.timeScale = 0f;
    }

    private void ReanudarJuego()
    {
        Time.timeScale = escalaTiempoAnterior;
    }

    public void AbrirDialogo()
    {
        if (panelDialogo == null || dialogoAbierto || tiendaAbierta)
            return;

        dialogoAbierto = true;

        PausarJuego();

        if (textoInteraccion != null)
            textoInteraccion.SetActive(false);

        panelDialogo.SetActive(true);
    }

    public void AbrirTienda()
    {
        if (panelTienda == null || panelDialogo == null)
            return;

        dialogoAbierto = false;
        tiendaAbierta = true;

        panelDialogo.SetActive(false);
        panelTienda.SetActive(true);
    }

    public void CerrarDialogo()
    {
        if (!dialogoAbierto) return;

        dialogoAbierto = false;

        if (panelDialogo != null)
            panelDialogo.SetActive(false);

        ReanudarJuego();

        if (jugadorCerca && textoInteraccion != null)
            textoInteraccion.SetActive(true);
    }

    public void CerrarTienda()
    {
        if (!tiendaAbierta) return;

        tiendaAbierta = false;

        if (panelTienda != null)
            panelTienda.SetActive(false);

        ReanudarJuego();

        if (jugadorCerca && textoInteraccion != null)
            textoInteraccion.SetActive(true);
    }
}
