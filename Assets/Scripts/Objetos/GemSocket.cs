
using UnityEngine;
using UnityEngine.InputSystem;

public class GemSocket : MonoBehaviour
{
    [Header("Tipo de gema que acepta")]
    [SerializeField] private TipoGema tipoGemaNecesaria;

    [Header("Interacción")]
    [SerializeField] private GameObject textoInteraccion;

    [Header("Visual de la gema colocada")]
    [SerializeField] private SpriteRenderer spriteGemaColocada;

    private bool jugadorCerca = false;
    private bool ocupado = false;
    private GemManager gemManager;

    private void Start()
    {
        gemManager = FindFirstObjectByType<GemManager>();

        if (textoInteraccion != null)
            textoInteraccion.SetActive(false);

        if (spriteGemaColocada != null)
            spriteGemaColocada.enabled = false;
    }

    private void Update()
    {
        if (!jugadorCerca || ocupado)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            ColocarGema();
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

    private void ColocarGema()
    {
        if (gemManager == null)
        {
            Debug.LogWarning("No se encuentra GemManager.");
            return;
        }

        if (!gemManager.ColocarGema(tipoGemaNecesaria))
        {
            Debug.Log("No tienes la gema correcta para este hueco.");
            return;
        }

        ocupado = true;

        if (spriteGemaColocada != null)
            spriteGemaColocada.enabled = true;

        if (textoInteraccion != null)
            textoInteraccion.SetActive(false);
    }
}
