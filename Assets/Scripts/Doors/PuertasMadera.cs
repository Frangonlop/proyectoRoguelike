
using UnityEngine;
using UnityEngine.Tilemaps;

public class PuertasMadera : MonoBehaviour
{
    [Header("Tilemaps de las puertas de madera")]
    [SerializeField] private Tilemap[] puertasMadera;

    private void Start()
    {
        ReproducirAnimaciones();
    }

    private void ReproducirAnimaciones()
    {
        if (puertasMadera == null || puertasMadera.Length == 0)
        {
            Debug.LogWarning("No se han asignado Tilemaps de puertas de madera.");
            return;
        }

        foreach (Tilemap puerta in puertasMadera)
        {
            if (puerta == null)
                continue;

            BoundsInt limites = puerta.cellBounds;

            foreach (Vector3Int posicion in limites.allPositionsWithin)
            {
                if (puerta.GetTile(posicion) != null)
                {
                    puerta.SetTileAnimationFlags(
                        posicion,
                        TileAnimationFlags.LoopOnce
                    );
                }
            }
        }

        Debug.Log("Animaciones de las puertas de madera iniciadas.");
    }
}
