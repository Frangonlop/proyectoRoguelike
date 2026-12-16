
using UnityEngine;

public class RotatingBlades : MonoBehaviour
{
    [Header("Daño")]
    [SerializeField] private int dano = 20;

    [Header("Empuje")]
    [SerializeField] private float distanciaEmpuje = 5f;

    [Header("Collider")]
    [SerializeField] private CircleCollider2D colliderCuchillas;

    private void Awake()
    {
        if (colliderCuchillas == null)
            colliderCuchillas = GetComponent<CircleCollider2D>();

        if (colliderCuchillas != null)
            colliderCuchillas.isTrigger = true;
        else
            Debug.LogError("RotatingBlades necesita un CircleCollider2D.", this);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerHealth vidaJugador = other.GetComponent<PlayerHealth>();

        if (vidaJugador == null)
            return;

        vidaJugador.RecibirDano(dano, transform.position, distanciaEmpuje);
    }
}
