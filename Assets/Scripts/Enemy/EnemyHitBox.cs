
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
        if (yaHaGolpeado) return;

        if (collision.CompareTag("Player"))
        {
            PlayerHealth salud = collision.GetComponent<PlayerHealth>();

            if (salud != null)
            {
                salud.RecibirDano(dano, transform.root.position);
                yaHaGolpeado = true;
            }
        }
    }
}
