
using UnityEngine;
using UnityEngine.Tilemaps;

public class SpikesTrap : MonoBehaviour
{
    [Header("Animacion de Tiled")]
    [SerializeField] private Tilemap tilemapPinchos;

    [Header("Fotogramas seguros (pinchos escondidos)")]
    [SerializeField] private int primerFrameSeguro = 0;
    [SerializeField] private int ultimoFrameSeguro = 0;

    [Header("Sincronizacion")]
    [SerializeField] private bool sincronizarTiles = true;
    [SerializeField] private bool mostrarFramesEnConsola = true;

    [Header("Collider de daño")]
    [SerializeField] private Collider2D colliderDanio;

    [Header("Daño y empuje")]
    [SerializeField] private int dano = 20;
    [SerializeField] private float fuerzaEmpuje = 5f;
    [SerializeField] private float tiempoEntreDanos = 1f;

    private Vector3Int celdaReferencia;
    private bool tieneCeldaReferencia;

    private int ultimoFrameDetectado = -1;
    private float siguienteDano;

    private void Start()
    {
        if (colliderDanio == null)
        {
            Debug.LogError(
                "No se ha asignado el Collider2D de los pinchos.",
                this
            );

            enabled = false;
            return;
        }

        if (tilemapPinchos == null)
        {
            Debug.LogError(
                "No se ha asignado el Tilemap de los pinchos.",
                this
            );

            colliderDanio.enabled = false;
            enabled = false;
            return;
        }

        colliderDanio.isTrigger = true;
        colliderDanio.enabled = false;

        BuscarCeldaAnimada();
    }

    private void Update()
    {
        if (!tieneCeldaReferencia)
            return;

        int frameActual =
            tilemapPinchos.GetAnimationFrame(celdaReferencia);

        if (frameActual < 0)
        {
            colliderDanio.enabled = false;
            return;
        }

        if (frameActual != ultimoFrameDetectado)
        {
            ultimoFrameDetectado = frameActual;

            if (mostrarFramesEnConsola)
            {
                Debug.Log(
                    "Pinchos: fotograma actual = " + frameActual,
                    this
                );
            }
        }

        // Comprobar si el fotograma actual es seguro.
        bool estaEscondido;

        if (primerFrameSeguro <= ultimoFrameSeguro)
        {
            estaEscondido =
                frameActual >= primerFrameSeguro &&
                frameActual <= ultimoFrameSeguro;
        }
        else
        {
            // Permite que los fotogramas seguros estén
            // repartidos entre el principio y el final del ciclo.
            estaEscondido =
                frameActual >= primerFrameSeguro ||
                frameActual <= ultimoFrameSeguro;
        }

        // El collider funciona mientras los pinchos no están escondidos.
        bool debeHacerDano = !estaEscondido;

        colliderDanio.enabled = debeHacerDano;
    }

    private void BuscarCeldaAnimada()
    {
        if (sincronizarTiles)
        {
            foreach (Vector3Int posicion in tilemapPinchos.cellBounds.allPositionsWithin)
            {
                if (tilemapPinchos.GetTile(posicion) == null)
                    continue;

                if (tilemapPinchos.GetAnimationFrameCount(posicion) > 0)
                {
                    tilemapPinchos.AddTileAnimationFlags(
                        posicion,
                        TileAnimationFlags.SyncAnimation
                    );
                }
            }
        }

        foreach (Vector3Int posicion in tilemapPinchos.cellBounds.allPositionsWithin)
        {
            if (tilemapPinchos.GetTile(posicion) == null)
                continue;

            int cantidadFrames =
                tilemapPinchos.GetAnimationFrameCount(posicion);

            if (cantidadFrames > 0)
            {
                celdaReferencia = posicion;
                tieneCeldaReferencia = true;

                Debug.Log(
                    "Animacion de pinchos detectada. " +
                    "Cantidad de fotogramas: " + cantidadFrames,
                    this
                );

                return;
            }
        }

        Debug.LogError(
            "No se ha encontrado ninguna celda animada en el Tilemap de los pinchos.",
            this
        );

        colliderDanio.enabled = false;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!colliderDanio.enabled)
            return;

        if (!other.CompareTag("Player"))
            return;

        if (Time.time < siguienteDano)
            return;

        PlayerHealth vidaJugador =
            other.GetComponent<PlayerHealth>();

        if (vidaJugador == null)
            return;

        vidaJugador.RecibirDano(
            dano,
            transform.position,
            fuerzaEmpuje
        );

        siguienteDano =
            Time.time + Mathf.Max(0.05f, tiempoEntreDanos);
    }

    private void OnDisable()
    {
        if (colliderDanio != null)
            colliderDanio.enabled = false;
    }
}
