
using UnityEngine;
using UnityEngine.InputSystem;

public class GemPickup : MonoBehaviour
{
    [Header("Tipo de gema")]
    [SerializeField] private TipoGema tipoGema;

    [Header("Interacción")]
    [SerializeField] private GameObject textoInteraccion;

    private bool jugadorCerca = false;
    private GemManager gemManager;

    private void Start()
    {
        gemManager = FindFirstObjectByType<GemManager>();

        if (textoInteraccion != null)
            textoInteraccion.SetActive(false);
    }

    private void Update()
    {
        if (!jugadorCerca)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            Recoger();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!EsJugador(collision))
            return;

        jugadorCerca = true;

        if (textoInteraccion != null)
            textoInteraccion.SetActive(true);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!EsJugador(collision))
            return;

        jugadorCerca = false;

        if (textoInteraccion != null)
            textoInteraccion.SetActive(false);
    }

    private bool EsJugador(Collider2D collision)
    {
        return collision.CompareTag("Player") ||
               collision.GetComponentInParent<PlayerController>() != null;
    }

    private void Recoger()
    {
        if (gemManager == null)
        {
            Debug.LogWarning("No se encuentra GemManager.");
            return;
        }

        if (!gemManager.RecogerGema(tipoGema))
        {
            Debug.LogWarning("Esta gema ya ha sido recogida.");
            return;
        }

        if (textoInteraccion != null)
            textoInteraccion.SetActive(false);

        Destroy(gameObject);
    }
}
