
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;
using System.Collections;

public class SistemaCofre : MonoBehaviour
{
    [Header("Animacion")]
    [SerializeField] private Tilemap cofre;

    [Header("Interfaz")]
    [SerializeField] private GameObject textoInteraccion;
    [SerializeField] private GameObject textoSinLlave;

    [Header("Recompensa")]
    [SerializeField] private int cantidadMonedas = 100;

    [Header("Sonido de apertura")]
    [SerializeField] private AudioClip sonidoApertura;
    [SerializeField] private AudioSource fuenteAudio;

    [Range(0f, 1f)]
    [SerializeField] private float volumenSonido = 1f;

    [Header("Duracion animacion")]
    [SerializeField] private float duracionAnimacion = 1.5f;

    private InventarioLlaves inventario;
    private PlayerCoins monedasJugador;

    private PlayerInput playerInput;
    private InputAction accionInteraccion;

    private bool jugadorCerca;
    private bool abierto;
    private bool abriendo;

    private void Start()
    {
        if (cofre != null)
            PausarTilemap(cofre);

        OcultarTextos();
    }

    private void Update()
    {
        if (jugadorCerca && !abierto && !abriendo)
        {
            ActualizarTexto();
        }
    }

    private void OnInteractionPerformed(InputAction.CallbackContext context)
    {
        if (!jugadorCerca || abierto || abriendo)
            return;

        if (inventario == null || inventario.Llaves <= 0)
        {
            Debug.Log("Necesitas una llave para abrir este cofre.");
            return;
        }

        if (monedasJugador == null)
        {
            Debug.LogError(
                "No se ha encontrado PlayerCoins en el jugador."
            );
            return;
        }

        if (inventario.UsarLlave())
        {
            // Guardar una referencia independiente al jugador
            PlayerCoins jugadorRecompensa = monedasJugador;

            OcultarTextos();

            StartCoroutine(AbrirCofre(jugadorRecompensa));
        }
    }

    private IEnumerator AbrirCofre(PlayerCoins jugadorRecompensa)
    {
        abriendo = true;

        // Reproducir sonido de apertura
        ReproducirSonidoApertura();

        // Reproducir animacion del cofre
        ReproducirUnaVez(cofre);

        // Esperar a que termine la animacion
        yield return new WaitForSeconds(duracionAnimacion);

        // Marcar el cofre como abierto
        abierto = true;
        abriendo = false;

        // Entregar recompensa al jugador que abrio el cofre
        if (jugadorRecompensa != null)
        {
            jugadorRecompensa.AddCoins(cantidadMonedas);

            Debug.Log(
                "Cofre abierto. Has conseguido " +
                cantidadMonedas + " monedas."
            );
        }
        else
        {
            Debug.LogError(
                "No se ha podido entregar la recompensa: " +
                "el jugador ya no existe."
            );
        }

        OcultarTextos();
    }

    private void ReproducirSonidoApertura()
    {
        if (sonidoApertura == null)
            return;

        if (fuenteAudio != null)
        {
            fuenteAudio.PlayOneShot(sonidoApertura, volumenSonido);
        }
        else
        {
            AudioSource.PlayClipAtPoint(
                sonidoApertura,
                transform.position,
                volumenSonido
            );
        }
    }

    private void ActualizarTexto()
    {
        bool tieneLlave = inventario != null && inventario.Llaves > 0;

        if (textoInteraccion != null)
            textoInteraccion.SetActive(tieneLlave);

        if (textoSinLlave != null)
            textoSinLlave.SetActive(!tieneLlave);
    }

    private void OcultarTextos()
    {
        if (textoInteraccion != null)
            textoInteraccion.SetActive(false);

        if (textoSinLlave != null)
            textoSinLlave.SetActive(false);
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
        if (!other.CompareTag("Player") || abierto || abriendo)
            return;

        inventario = other.GetComponent<InventarioLlaves>();
        monedasJugador = other.GetComponent<PlayerCoins>();
        playerInput = other.GetComponent<PlayerInput>();

        if (inventario == null)
            return;

        if (playerInput == null)
        {
            Debug.LogError(
                "No se ha encontrado PlayerInput en el jugador."
            );
            return;
        }

        accionInteraccion = playerInput.actions.FindAction("Interaction");

        if (accionInteraccion == null)
        {
            Debug.LogError(
                "No se ha encontrado la accion Interaction."
            );
            return;
        }

        accionInteraccion.performed -= OnInteractionPerformed;
        accionInteraccion.performed += OnInteractionPerformed;

        jugadorCerca = true;

        ActualizarTexto();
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

        OcultarTextos();

        inventario = null;
        monedasJugador = null;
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

        OcultarTextos();
    }
}
