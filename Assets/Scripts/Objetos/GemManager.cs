
using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

public enum TipoGema
{
    Azul,
    Roja,
    Verde
}

public class GemManager : MonoBehaviour
{
    [Header("Puerta final")]
    [SerializeField] private DoorSceneTransition puertaFinal;
    [SerializeField] private Tilemap tilemapPuerta;

    [Header("Colision de la puerta")]
    [SerializeField] private Collider2D colisionPuerta;

    [Header("Animacion de la puerta")]
    [SerializeField] private float duracionAnimacion = 1.5f;

    private bool tieneAzul = false;
    private bool tieneRoja = false;
    private bool tieneVerde = false;

    private bool azulColocada = false;
    private bool rojaColocada = false;
    private bool verdeColocada = false;

    private int gemasColocadas = 0;
    private const int TOTAL_GEMAS = 3;

    private bool puertaAbriendose = false;

    private void Start()
    {
        // Desactivar la transición hasta abrir la puerta.
        if (puertaFinal != null)
            puertaFinal.enabled = false;

        // Mantener la puerta bloqueada.
        if (colisionPuerta != null)
            colisionPuerta.enabled = true;

        PausarAnimacionPuerta();
    }

    public bool RecogerGema(TipoGema tipo)
    {
        switch (tipo)
        {
            case TipoGema.Azul:
                if (tieneAzul || azulColocada) return false;
                tieneAzul = true;
                break;

            case TipoGema.Roja:
                if (tieneRoja || rojaColocada) return false;
                tieneRoja = true;
                break;

            case TipoGema.Verde:
                if (tieneVerde || verdeColocada) return false;
                tieneVerde = true;
                break;
        }

        Debug.Log("Gema recogida: " + tipo);
        return true;
    }

    public bool ColocarGema(TipoGema tipo)
    {
        switch (tipo)
        {
            case TipoGema.Azul:
                if (!tieneAzul || azulColocada) return false;
                tieneAzul = false;
                azulColocada = true;
                break;

            case TipoGema.Roja:
                if (!tieneRoja || rojaColocada) return false;
                tieneRoja = false;
                rojaColocada = true;
                break;

            case TipoGema.Verde:
                if (!tieneVerde || verdeColocada) return false;
                tieneVerde = false;
                verdeColocada = true;
                break;
        }

        gemasColocadas++;

        Debug.Log("Gema colocada: " + tipo);

        if (gemasColocadas >= TOTAL_GEMAS)
            AbrirPuerta();

        return true;
    }

    private void AbrirPuerta()
    {
        if (puertaAbriendose)
            return;

        puertaAbriendose = true;

        Debug.Log("¡Las tres gemas están colocadas! Abriendo puerta.");

        ReproducirAnimacionPuerta();

        StartCoroutine(EsperarAperturaPuerta());
    }

    private IEnumerator EsperarAperturaPuerta()
    {
        yield return new WaitForSeconds(duracionAnimacion);

        // Desbloquear el paso cuando termine la animación.
        if (colisionPuerta != null)
            colisionPuerta.enabled = false;

        // Activar la transición de la puerta.
        if (puertaFinal != null)
            puertaFinal.enabled = true;

        Debug.Log("Puerta abierta. Colisión desactivada y transición activada.");
    }

    private void PausarAnimacionPuerta()
    {
        if (tilemapPuerta == null)
        {
            Debug.LogWarning("No se ha asignado el Tilemap de la puerta.");
            return;
        }

        BoundsInt limites = tilemapPuerta.cellBounds;

        foreach (Vector3Int posicion in limites.allPositionsWithin)
        {
            if (tilemapPuerta.GetTile(posicion) != null)
            {
                tilemapPuerta.SetTileAnimationFlags(
                    posicion,
                    TileAnimationFlags.PauseAnimation
                );
            }
        }
    }

    private void ReproducirAnimacionPuerta()
    {
        if (tilemapPuerta == null)
        {
            Debug.LogError("No se ha asignado el Tilemap de la puerta.");
            return;
        }

        BoundsInt limites = tilemapPuerta.cellBounds;

        foreach (Vector3Int posicion in limites.allPositionsWithin)
        {
            if (tilemapPuerta.GetTile(posicion) != null)
            {
                tilemapPuerta.SetTileAnimationFlags(
                    posicion,
                    TileAnimationFlags.LoopOnce
                );
            }
        }
    }
}
