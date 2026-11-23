using UnityEngine;

public class EnemyHitbox : MonoBehaviour
{
    [SerializeField] private int dano = 15;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerHealth saludJugador = collision.GetComponent<PlayerHealth>();
            if (saludJugador != null)
            {
                saludJugador.RecibirDano(dano, transform.root.position);
            }
        }
    }
}
