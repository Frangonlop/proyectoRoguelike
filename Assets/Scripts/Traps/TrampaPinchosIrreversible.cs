
using UnityEngine;
using UnityEngine.Tilemaps;

public class TrampaPinchosIrreversible : MonoBehaviour
{
    [Header("Animacion de los pinchos")]
    [SerializeField] private Tilemap tilemapPinchos;

    [Header("Colisiones")]
    [SerializeField] private Collider2D triggerActivacion;
    [SerializeField] private Collider2D barreraRetroceso;

    [Header("Configuracion")]
    [SerializeField] private string tagJugador = "Player";

    private bool trampaActivada = false;

    private void Start()
    {
        // La barrera comienza desactivada.
        if (barreraRetroceso != null)
            barreraRetroceso.enabled = false;

        // Pausar inicialmente la animacion.
        PausarAnimacion();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (trampaActivada)
            return;

        if (!collision.CompareTag(tagJugador))
            return;

        ActivarTrampa();
    }

    private void ActivarTrampa()
    {
        if (trampaActivada)
            return;

        trampaActivada = true;

        // Reproducir la animacion una unica vez.
        ReproducirAnimacionUnaVez();

        // Activar el bloqueo del camino de vuelta.
        if (barreraRetroceso != null)
            barreraRetroceso.enabled = true;

        // Desactivar el trigger para impedir nuevas activaciones.
        if (triggerActivacion != null)
            triggerActivacion.enabled = false;

        Debug.Log("Pinchos activados. Camino de vuelta bloqueado.");
    }

    private void PausarAnimacion()
    {
        if (tilemapPinchos == null)
            return;

        BoundsInt limites = tilemapPinchos.cellBounds;

        foreach (Vector3Int posicion in limites.allPositionsWithin)
        {
            if (tilemapPinchos.GetTile(posicion) != null)
            {
                tilemapPinchos.SetTileAnimationFlags(
                    posicion,
                    TileAnimationFlags.PauseAnimation
                );
            }
        }
    }

    private void ReproducirAnimacionUnaVez()
    {
        if (tilemapPinchos == null)
            return;

        BoundsInt limites = tilemapPinchos.cellBounds;

        foreach (Vector3Int posicion in limites.allPositionsWithin)
        {
            if (tilemapPinchos.GetTile(posicion) != null)
            {
                tilemapPinchos.SetTileAnimationFlags(
                    posicion,
                    TileAnimationFlags.LoopOnce
                );
            }
        }
    }
}
