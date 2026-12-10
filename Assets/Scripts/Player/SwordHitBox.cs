
using UnityEngine;

public class SwordHitbox : MonoBehaviour
{
    [Header("Daño del arma")]
    [SerializeField] private int dano = 20;

    public int Dano => dano;
    public void UpgradeDamage(int amount)
    {
        dano += amount;
        Debug.Log("Daño de espada aumentado a: " + dano);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            EnemyHealth saludEnemigo = collision.GetComponent<EnemyHealth>();

            if (saludEnemigo != null)
            {
                saludEnemigo.RecibirDano(dano, transform.parent.position);
            }
        }
    }

    public void CargarDano(int danoGuardado)
    {
        dano = danoGuardado;
    }
}
