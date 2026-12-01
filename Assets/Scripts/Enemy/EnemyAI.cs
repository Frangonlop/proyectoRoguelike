using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Distancias")]
    [SerializeField] private float velocidad = 2.5f;
    [SerializeField] private float rangoDeteccion = 6f;
    [SerializeField] private float rangoAtaqueCorriendo = 2.2f; // Distancia para embestir corriendo
    [SerializeField] private float rangoAtaqueParado = 1.1f;    // Distancia para golpear quieto

    [Header("Combate")]
    [SerializeField] private float tiempoEntreAtaques = 1.5f;
    [SerializeField] private float velocidadEmbestida = 3.5f; // Impulso al atacar corriendo
    private float tiempoUltimoAtaque = -10f;

    private Transform jugador;
    private Rigidbody2D rb;
    private Animator animator;

    [HideInInspector] public bool estaAturdido = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        if (animator != null)
        {
            animator.SetFloat("Horizontal", 0f);
            animator.SetFloat("Vertical", -1f);
        }
    }

    private void Start()
    {
        GameObject objetoJugador = GameObject.FindGameObjectWithTag("Player");
        if (objetoJugador != null)
        {
            jugador = objetoJugador.transform;
        }
    }

    private void FixedUpdate()
    {
        if (jugador == null || estaAturdido) return;

        AnimatorStateInfo estadoActual = animator.GetCurrentAnimatorStateInfo(0);

        // Si está ejecutando el ataque parado, se queda quieto en el sitio
        if (estadoActual.IsName("Attack") || estadoActual.IsName("Hurt"))
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // Si está ejecutando el ataque corriendo, sigue avanzando un poco durante el tajo
        if (estadoActual.IsName("RunAttack"))
        {
            return;
        }

        float distancia = Vector2.Distance(transform.position, jugador.position);
        Vector2 direccion = ((Vector2)jugador.position - (Vector2)transform.position).normalized;

        // 1. Muy cerca: Ataque parado
        if (distancia <= rangoAtaqueParado)
        {
            rb.linearVelocity = Vector2.zero;
            animator.SetBool("Moviendo", false);
            ActualizarDireccion(direccion);

            if (Time.time >= tiempoUltimoAtaque + tiempoEntreAtaques)
            {
                tiempoUltimoAtaque = Time.time;
                animator.SetTrigger("Atacar");
            }
        }
        // 2. Media distancia mientras te persigue: Ataque corriendo
        else if (distancia <= rangoAtaqueCorriendo && Time.time >= tiempoUltimoAtaque + tiempoEntreAtaques)
        {
            tiempoUltimoAtaque = Time.time;
            ActualizarDireccion(direccion);
            rb.linearVelocity = direccion * velocidadEmbestida;
            animator.SetTrigger("AtacarCorriendo");
        }
        // 3. Persecución normal
        else if (distancia <= rangoDeteccion)
        {
            rb.linearVelocity = direccion * velocidad;
            ActualizarDireccion(direccion);
            animator.SetBool("Moviendo", true);
        }
        // 4. Fuera de rango
        else
        {
            rb.linearVelocity = Vector2.zero;
            animator.SetBool("Moviendo", false);
        }
    }

    private void ActualizarDireccion(Vector2 direccion)
    {
        if (animator != null && direccion.sqrMagnitude > 0.01f)
        {
            animator.SetFloat("Horizontal", direccion.x);
            animator.SetFloat("Vertical", direccion.y);
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Punto blanco: posición real del Transform
        Gizmos.color = Color.white;
        Gizmos.DrawSphere(transform.position, 0.1f);

        // Círculo de detección
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, rangoDeteccion);

        // Ataque corriendo
        Gizmos.color = new Color(1f, 0.5f, 0f);
        Gizmos.DrawWireSphere(transform.position, rangoAtaqueCorriendo);

        // Ataque parado
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, rangoAtaqueParado);
    }
}
