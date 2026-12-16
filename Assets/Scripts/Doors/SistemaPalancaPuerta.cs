
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;
using System.Collections;

public class SistemaPalancaPuerta : MonoBehaviour
{
    [Header("Animaciones")]
    [SerializeField] private Tilemap palanca;
    [SerializeField] private Tilemap puerta;

    [Header("Colision puerta")]
    [SerializeField] private Collider2D colisionPuerta;

    [Header("Interfaz")]
    [SerializeField] private GameObject textoInteraccion;

    [Header("Duracion animaciones")]
    [SerializeField] private float duracionPalanca = 1f;
    [SerializeField] private float duracionPuerta = 1.5f;

    private PlayerInput playerInput;
    private InputAction accionInteraccion;

    private bool jugadorCerca;
    private bool activado;

    private void Start()
    {
        if (palanca != null)
            PausarTilemap(palanca);

        if (puerta != null)
            PausarTilemap(puerta);

        if (textoInteraccion != null)
            textoInteraccion.SetActive(false);
    }

    private void OnInteractionPerformed(InputAction.CallbackContext context)
    {
        if (!jugadorCerca || activado)
            return;

        if (textoInteraccion != null)
            textoInteraccion.SetActive(false);

        StartCoroutine(SecuenciaApertura());
    }

    private IEnumerator SecuenciaApertura()
    {
        activado = true;

        // Animacion de la palanca
        if (palanca != null)
            ReproducirTilemap(palanca);

        yield return new WaitForSeconds(duracionPalanca);

        if (palanca != null)
            PausarTilemap(palanca);

        // Animacion de la puerta una sola vez
        if (puerta != null)
            ReproducirUnaVez(puerta);

        yield return new WaitForSeconds(duracionPuerta);

        // Desactivar colision de la puerta
        if (colisionPuerta != null)
            colisionPuerta.enabled = false;
    }

    private void PausarTilemap(Tilemap mapa)
    {
        if (mapa == null) return;

        foreach (Vector3Int posicion in mapa.cellBounds.allPositionsWithin)
        {
            if (mapa.GetTile(posicion) != null)
            {
                mapa.SetTileAnimationFlags(
                    posicion,
                    TileAnimationFlags.PauseAnimation
                );
            }
        }
    }

    private void ReproducirTilemap(Tilemap mapa)
    {
        if (mapa == null) return;

        foreach (Vector3Int posicion in mapa.cellBounds.allPositionsWithin)
        {
            if (mapa.GetTile(posicion) != null)
            {
                mapa.SetTileAnimationFlags(
                    posicion,
                    TileAnimationFlags.None
                );
            }
        }
    }

    private void ReproducirUnaVez(Tilemap mapa)
    {
        if (mapa == null) return;

        foreach (Vector3Int posicion in mapa.cellBounds.allPositionsWithin)
        {
            if (mapa.GetTile(posicion) != null)
            {
                mapa.SetTileAnimationFlags(
                    posicion,
                    TileAnimationFlags.LoopOnce
                );
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || activado)
            return;

        playerInput = other.GetComponent<PlayerInput>();

        if (playerInput == null)
        {
            Debug.LogError(
                "No se ha encontrado PlayerInput en el jugador.",
                this
            );
            return;
        }

        accionInteraccion = playerInput.actions.FindAction("Interaction");

        if (accionInteraccion == null)
        {
            Debug.LogError(
                "No se ha encontrado la accion Interaction.",
                this
            );
            return;
        }

        accionInteraccion.performed -= OnInteractionPerformed;
        accionInteraccion.performed += OnInteractionPerformed;

        jugadorCerca = true;

        if (textoInteraccion != null)
            textoInteraccion.SetActive(true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (accionInteraccion != null)
        {
            accionInteraccion.performed -= OnInteractionPerformed;
            accionInteraccion = null;
        }

        jugadorCerca = false;

        if (textoInteraccion != null)
            textoInteraccion.SetActive(false);

        playerInput = null;
    }

    private void OnDisable()
    {
        if (accionInteraccion != null)
        {
            accionInteraccion.performed -= OnInteractionPerformed;
            accionInteraccion = null;
        }

        jugadorCerca = false;

        if (textoInteraccion != null)
            textoInteraccion.SetActive(false);
    }
}
