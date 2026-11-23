using UnityEngine;

public class SwordHitbox : MonoBehaviour
{
    [SerializeField] private int dano = 20;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            // Buscamos el script de vida en el enemigo golpeado
            EnemyHealth saludEnemigo = collision.GetComponent<EnemyHealth>();

            if (saludEnemigo != null)
            {
                // Le pasamos el daño y la posición del Player (transform.parent.position)
                saludEnemigo.RecibirDano(dano, transform.parent.position);
            }
        }
    }
}
