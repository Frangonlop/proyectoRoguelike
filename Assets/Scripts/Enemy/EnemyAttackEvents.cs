
using UnityEngine;

public class EnemyAttackEvents : MonoBehaviour
{
    private EnemyHitbox hitbox;
    private Animator animator;

    [SerializeField] private float distancia = 0.5f;

    private Vector2 ultimaDireccion = Vector2.down;

    private void Awake()
    {
        hitbox = GetComponentInChildren<EnemyHitbox>(true);
        animator = GetComponent<Animator>();
    }

    public void ActivarHitbox()
    {
        if (hitbox == null || animator == null) return;

        float x = animator.GetFloat("Horizontal");
        float y = animator.GetFloat("Vertical");

        Vector2 direccion = new Vector2(x, y);

        if (direccion.sqrMagnitude > 0.01f)
            ultimaDireccion = direccion.normalized;

        hitbox.transform.localPosition = ultimaDireccion * distancia;

        hitbox.ActivarHitbox();
    }

    public void DesactivarHitbox()
    {
        if (hitbox != null)
            hitbox.DesactivarHitbox();
    }
}
