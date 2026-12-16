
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
    private float escalaTiempoAnterior = 1f;

    private void Start()
    {
        if (panelConfirmacion != null)
            panelConfirmacion.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Comprobar que quien entra es el jugador
        if (!collision.CompareTag("Player") &&
            collision.GetComponentInParent<PlayerController>() == null)
            return;

        if (cambioIniciado)
            return;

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
            return;
        }

        cambioIniciado = true;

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
        cambioIniciado = false;
    }

    private void CambiarEscena()
    {
        if (string.IsNullOrEmpty(escenaDestino))
        {
            Debug.LogWarning("No has asignado el nombre de la escena destino.");
            cambioIniciado = false;
            return;
        }

        cambioIniciado = true;
        Time.timeScale = 1f;

        SceneManager.LoadScene(escenaDestino);
    }
}
