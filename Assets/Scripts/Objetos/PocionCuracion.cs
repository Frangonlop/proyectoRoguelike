
using UnityEngine;

public class PocionCuracion : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] private int cantidadCuracion = 25;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        PlayerHealth saludJugador = collision.GetComponent<PlayerHealth>();

        if (saludJugador == null) return;

        saludJugador.Curar(cantidadCuracion);

        Destroy(gameObject);
    }
}
