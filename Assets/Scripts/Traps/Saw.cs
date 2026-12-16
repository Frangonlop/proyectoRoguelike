
using UnityEngine;

public class Saw : MonoBehaviour
{
    [Header("Daño")]
    [SerializeField] private int dano = 20;

    [Header("Empuje")]
    [SerializeField] private float distanciaEmpuje = 5f;

    [Header("Collider")]
    [SerializeField] private Collider2D colliderSierra;

    private void Awake()
    {
        if (colliderSierra == null)
            colliderSierra = GetComponent<Collider2D>();

        if (colliderSierra != null)
        {
            colliderSierra.isTrigger = true;
        }
        else
        {
            Debug.LogError(
                "Saw necesita un Collider2D.",
                this
            );
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerHealth vidaJugador = other.GetComponent<PlayerHealth>();

        if (vidaJugador == null)
            return;

        // Aplicar daño y empuje desde la posición de la sierra.
        vidaJugador.RecibirDano(
            dano,
            transform.position,
            distanciaEmpuje
        );
    }
}
