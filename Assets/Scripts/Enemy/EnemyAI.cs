
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Distancias")]
    [SerializeField] private float velocidad = 2.5f;
    [SerializeField] private float velocidadCorrer = 4f;
    [SerializeField] private float distanciaParaCorrer = 4f;
    [SerializeField] private float rangoDeteccion = 10f;

    [SerializeField] private float rangoAtaqueCorriendo = 2.2f;
    [SerializeField] private float rangoAtaqueParado = 1.1f;

    [Header("Combate")]
    [SerializeField] private float tiempoEntreAtaques = 1.5f;
    [SerializeField] private float velocidadEmbestida = 3.5f;

    [Header("Configuración de embestida")]
    [SerializeField] private bool usarEmbestida = true;

    [Header("Ataque a distancia")]
    [SerializeField] private bool usarAtaqueDistancia = true;
    [SerializeField] private GameObject esferaPrefab;
    [SerializeField] private Transform puntoEsferaIzq;
    [SerializeField] private Transform puntoEsferaDer;
    [SerializeField] private float rangoDisparoEsferas = 7f;
    [SerializeField] private float tiempoEntreDisparos = 3f;

    private float tiempoUltimoDisparo = -10f;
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
            animator.SetBool("Moviendo", false);
            animator.SetBool("Corriendo", false);
        }
    }

    private void Start()
    {
        GameObject objetoJugador =
            GameObject.FindGameObjectWithTag("Player");

        if (objetoJugador != null)
        {
            jugador = objetoJugador.transform;
        }
        else
        {
            Debug.LogWarning("No se encontró el objeto con Tag Player.");
        }
    }

    private void FixedUpdate()
    {
        if (rb == null || jugador == null)
            return;

        if (estaAturdido)
        {
            DetenerMovimiento();
            return;
        }

        // Comprobar animaciones actuales
        if (animator != null)
        {
            AnimatorStateInfo estadoActual =
                animator.GetCurrentAnimatorStateInfo(0);

            // Esperar a que terminen los ataques
            if (estadoActual.IsName("Attack") ||
                (usarAtaqueDistancia &&
                 estadoActual.IsName("RangedAttack")))
            {
                DetenerMovimiento();
                return;
            }

            // Mantener la embestida
            if (usarEmbestida &&
                estadoActual.IsName("RunAttack"))
            {
                return;
            }
        }

        // Calcular distancia al jugador
        float distancia = Vector2.Distance(
            transform.position,
            jugador.position
        );

        Vector2 direccion =
            ((Vector2)jugador.position -
            (Vector2)transform.position).normalized;

        // 1. ATAQUE CUERPO A CUERPO
        if (distancia <= rangoAtaqueParado)
        {
            DetenerMovimiento();

            ActualizarDireccion(direccion);

            if (Time.time >= tiempoUltimoAtaque + tiempoEntreAtaques)
            {
                tiempoUltimoAtaque = Time.time;

                if (animator != null)
                    animator.SetTrigger("Atacar");
            }
        }

        // 2. EMBESTIDA
        else if (usarEmbestida &&
                 distancia <= rangoAtaqueCorriendo &&
                 Time.time >= tiempoUltimoAtaque + tiempoEntreAtaques)
        {
            tiempoUltimoAtaque = Time.time;

            rb.linearVelocity = direccion * velocidadEmbestida;

            ActualizarDireccion(direccion);

            if (animator != null)
            {
                animator.SetBool("Moviendo", false);
                animator.SetBool("Corriendo", false);
                animator.SetTrigger("AtacarCorriendo");
            }
        }

        // 3. ATAQUE MÁGICO A DISTANCIA
        else if (usarAtaqueDistancia &&
                 distancia <= rangoDisparoEsferas &&
                 distancia <= rangoDeteccion)
        {
            DetenerMovimiento();

            ActualizarDireccion(direccion);

            if (Time.time >= tiempoUltimoDisparo + tiempoEntreDisparos)
            {
                tiempoUltimoDisparo = Time.time;

                if (animator != null)
                    animator.SetTrigger("AtacarDistancia");

                DispararEsferas();
            }
        }

        // 4. PERSECUCIÓN CORRIENDO
        else if (distancia >= distanciaParaCorrer &&
                 distancia <= rangoDeteccion)
        {
            rb.linearVelocity = direccion * velocidadCorrer;

            ActualizarDireccion(direccion);

            if (animator != null)
            {
                animator.SetBool("Moviendo", true);
                animator.SetBool("Corriendo", true);
            }
        }

        // 5. PERSECUCIÓN CAMINANDO
        else if (distancia <= rangoDeteccion)
        {
            rb.linearVelocity = direccion * velocidad;

            ActualizarDireccion(direccion);

            if (animator != null)
            {
                animator.SetBool("Moviendo", true);
                animator.SetBool("Corriendo", false);
            }
        }

        // 6. JUGADOR FUERA DEL RANGO: QUIETO
        else
        {
            DetenerMovimiento();
        }
    }

    private void DetenerMovimiento()
    {
        rb.linearVelocity = Vector2.zero;

        if (animator != null)
        {
            animator.SetBool("Moviendo", false);
            animator.SetBool("Corriendo", false);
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
        Gizmos.color = Color.white;
        Gizmos.DrawSphere(transform.position, 0.1f);

        // Detección
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, rangoDeteccion);

        // Distancia para correr
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, distanciaParaCorrer);

        // Embestida
        Gizmos.color = new Color(1f, 0.5f, 0f);
        Gizmos.DrawWireSphere(transform.position, rangoAtaqueCorriendo);

        // Ataque parado
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, rangoAtaqueParado);

        // Ataque mágico
        if (usarAtaqueDistancia)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(transform.position, rangoDisparoEsferas);
        }
    }

    private void DispararEsferas()
    {
        if (!usarAtaqueDistancia || esferaPrefab == null)
            return;

        if (puntoEsferaIzq != null)
        {
            Instantiate(
                esferaPrefab,
                puntoEsferaIzq.position,
                Quaternion.identity
            );
        }

        if (puntoEsferaDer != null)
        {
            Instantiate(
                esferaPrefab,
                puntoEsferaDer.position,
                Quaternion.identity
            );
        }
    }
}
