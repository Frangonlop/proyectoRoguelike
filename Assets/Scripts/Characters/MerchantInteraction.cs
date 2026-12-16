
using UnityEngine;
using UnityEngine.InputSystem;

public class MerchantInteraction : MonoBehaviour
{
    [Header("Interfaz")]
    [SerializeField] private GameObject textoInteraccion;
    [SerializeField] private GameObject panelDialogo;
    [SerializeField] private GameObject panelTienda;

    private bool jugadorCerca = false;
    private bool dialogoAbierto = false;
    private bool tiendaAbierta = false;

    public bool InterfazAbierta => dialogoAbierto || tiendaAbierta;

    private float escalaTiempoAnterior = 1f;

    private PlayerController jugador;

    private void Start()
    {
        jugador = FindFirstObjectByType<PlayerController>();

        if (textoInteraccion != null)
            textoInteraccion.SetActive(false);

        if (panelDialogo != null)
            panelDialogo.SetActive(false);

        if (panelTienda != null)
            panelTienda.SetActive(false);
    }

    private void Update()
    {
        if (jugadorCerca && !dialogoAbierto && !tiendaAbierta)
        {
            if (Keyboard.current != null &&
                Keyboard.current.eKey.wasPressedThisFrame)
            {
                AbrirDialogo();
            }
        }

        // Cerrar diálogo o tienda con ESC.
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (tiendaAbierta)
                CerrarTienda();
            else if (dialogoAbierto)
                CerrarDialogo();
        }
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

    private void BloquearJugador(bool bloquear)
    {
        if (jugador == null)
            jugador = FindFirstObjectByType<PlayerController>();

        if (jugador != null)
            jugador.BloquearControles(bloquear);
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
        if (panelDialogo == null) return;

        dialogoAbierto = true;

        BloquearJugador(true);
        PausarJuego();

        if (textoInteraccion != null)
            textoInteraccion.SetActive(false);

        panelDialogo.SetActive(true);
    }

    public void AbrirTienda()
    {
        if (panelTienda == null || panelDialogo == null) return;

        dialogoAbierto = false;
        tiendaAbierta = true;

        // Los controles siguen bloqueados al pasar a la tienda.
        BloquearJugador(true);

        panelDialogo.SetActive(false);
        panelTienda.SetActive(true);
    }

    public void CerrarDialogo()
    {
        dialogoAbierto = false;

        if (panelDialogo != null)
            panelDialogo.SetActive(false);

        ReanudarJuego();
        BloquearJugador(false);

        if (jugadorCerca && textoInteraccion != null)
            textoInteraccion.SetActive(true);
    }

    public void CerrarTienda()
    {
        tiendaAbierta = false;

        if (panelTienda != null)
            panelTienda.SetActive(false);

        ReanudarJuego();

        // Reactivar los controles al cerrar la tienda.
        BloquearJugador(false);

        if (jugadorCerca && textoInteraccion != null)
            textoInteraccion.SetActive(true);
    }
}
