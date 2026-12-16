
using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorSceneTransition : MonoBehaviour
{
    [Header("Cambio de escena")]
    [SerializeField] private string escenaDestino;

    [Header("Confirmación")]
    [SerializeField] private bool pedirConfirmacion = false;
    [SerializeField] private GameObject panelConfirmacion;

    private bool cambioIniciado = false;
    private bool avisoMostrado = false;
    private float escalaTiempoAnterior = 1f;

    private PlayerController jugador;

    private void Start()
    {
        jugador = FindFirstObjectByType<PlayerController>();

        if (panelConfirmacion != null)
            panelConfirmacion.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player") &&
            collision.GetComponentInParent<PlayerController>() == null)
            return;

        if (avisoMostrado || cambioIniciado)
            return;

        avisoMostrado = true;

        if (pedirConfirmacion)
        {
            AbrirConfirmacion();
        }
        else
        {
            CambiarEscena();
        }
    }

    private void AbrirConfirmacion()
    {
        if (panelConfirmacion == null)
        {
            Debug.LogWarning("No has asignado el Panel de Confirmación.");
            avisoMostrado = false;
            return;
        }

        cambioIniciado = true;

        // Bloquear controles antes de mostrar el panel.
        if (jugador == null)
            jugador = FindFirstObjectByType<PlayerController>();

        if (jugador != null)
            jugador.BloquearControles(true);

        escalaTiempoAnterior = Time.timeScale;
        Time.timeScale = 0f;

        panelConfirmacion.SetActive(true);
    }

    public void ConfirmarEntrada()
    {
        if (!cambioIniciado)
            return;

        Time.timeScale = 1f;
        CambiarEscena();
    }

    public void CancelarEntrada()
    {
        if (!cambioIniciado)
            return;

        panelConfirmacion.SetActive(false);

        Time.timeScale = escalaTiempoAnterior;

        // Reactivar los controles al cancelar.
        if (jugador != null)
            jugador.BloquearControles(false);

        cambioIniciado = false;
        avisoMostrado = false;
    }

    private void CambiarEscena()
    {
        if (string.IsNullOrEmpty(escenaDestino))
        {
            Debug.LogWarning("No has asignado el nombre de la escena destino.");

            if (jugador != null)
                jugador.BloquearControles(false);

            cambioIniciado = false;
            avisoMostrado = false;
            return;
        }

        cambioIniciado = true;
        Time.timeScale = 1f;

        SceneManager.LoadScene(escenaDestino);
    }
}
