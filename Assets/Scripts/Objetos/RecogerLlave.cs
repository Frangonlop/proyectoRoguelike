
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;

public class RecogerLlave : MonoBehaviour
{
    [Header("Tilemap de esta llave")]
    [SerializeField] private Tilemap tilemapLlave;

    [Header("Interfaz")]
    [SerializeField] private GameObject textoInteraccion;

    private InventarioLlaves inventario;

    private PlayerInput playerInput;
    private InputAction accionInteraccion;

    private bool jugadorCerca;
    private bool recogida;

    private Vector3Int posicionLlave;

    private void Start()
    {
        if (tilemapLlave == null)
        {
            Debug.LogError(
                "No se ha asignado el Tilemap de esta llave.",
                this
            );
            return;
        }

        // Buscar el tile mas cercano al centro del trigger
        Vector3 posicionTrigger = transform.position;

        Collider2D trigger = GetComponent<Collider2D>();

        if (trigger != null)
            posicionTrigger = trigger.bounds.center;

        float distanciaMinima = float.MaxValue;
        bool encontrada = false;

        foreach (Vector3Int posicion in tilemapLlave.cellBounds.allPositionsWithin)
        {
            if (tilemapLlave.GetTile(posicion) == null)
                continue;

            Vector3 centroTile = tilemapLlave.GetCellCenterWorld(posicion);

            float distancia = Vector2.Distance(
                posicionTrigger,
                centroTile
            );

            if (distancia < distanciaMinima)
            {
                distanciaMinima = distancia;
                posicionLlave = posicion;
                encontrada = true;
            }
        }

        if (!encontrada)
        {
            Debug.LogWarning(
                "No se han encontrado tiles en el Tilemap de esta llave.",
                this
            );

            recogida = true;
        }

        if (textoInteraccion != null)
            textoInteraccion.SetActive(false);
    }

    private void OnInteractionPerformed(InputAction.CallbackContext context)
    {
        if (!jugadorCerca || recogida)
            return;

        Recoger();
    }

    private void Recoger()
    {
        if (inventario == null || tilemapLlave == null || recogida)
            return;

        recogida = true;

        // Añadir llave al inventario
        inventario.AnadirLlave();

        // Eliminar solamente el tile de esta llave
        tilemapLlave.SetTile(posicionLlave, null);

        if (textoInteraccion != null)
            textoInteraccion.SetActive(false);

        jugadorCerca = false;

        // Desactivar este trigger
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || recogida)
            return;

        inventario = other.GetComponent<InventarioLlaves>();
        playerInput = other.GetComponent<PlayerInput>();

        if (inventario == null)
            return;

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
                "No se ha encontrado la accion Interaction en el Input Actions.",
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

        inventario = null;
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
