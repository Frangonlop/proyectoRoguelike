using UnityEngine;

public class EnemyHitbox : MonoBehaviour
{
    [SerializeField] private int dano = 15;

    private Collider2D hitbox;
    private bool yaHaGolpeado;

    private void Awake()
    {
        hitbox = GetComponent<Collider2D>();
        hitbox.isTrigger = true;
        hitbox.enabled = false;
    }

    public void ActivarHitbox()
    {
        yaHaGolpeado = false;
        hitbox.enabled = true;
    }

    public void DesactivarHitbox()
    {
        hitbox.enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        ComprobarImpacto(collision);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        ComprobarImpacto(collision);
    }

    private void ComprobarImpacto(Collider2D collision)
    {
        if (yaHaGolpeado)
            return;

        PlayerController jugador =
            collision.GetComponentInParent<PlayerController>();

        if (jugador == null)
            return;

        EnemyHealth enemigo =
            GetComponentInParent<EnemyHealth>();

        // Primero intentamos hacer parry.
        if (jugador.IntentarParry(enemigo))
        {
            Debug.Log("PARRY DETECTADO: daño bloqueado.");
            yaHaGolpeado = true;
            return;
        }

        // Si no hay parry, aplicamos daño normal.
        PlayerHealth salud =
            collision.GetComponentInParent<PlayerHealth>();

        if (salud != null)
        {
            Debug.Log("El enemigo ha golpeado al jugador.");
            salud.RecibirDano(dano, transform.root.position);
            yaHaGolpeado = true;
        }
    }
}