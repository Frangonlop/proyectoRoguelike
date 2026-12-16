
using System.Collections;
using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Estadísticas")]
    [SerializeField] private int vidaMaxima = 60;
    private int vidaActual;

    [Header("Jefe final")]
    [SerializeField] private bool esJefeFinal = false;

    [Header("Feedback Visual y Físico")]
    [SerializeField] private float fuerzaEmpuje = 6f;
    [SerializeField] private float duracionParpadeo = 0.12f;
    [SerializeField] private float tiempoDesaparecer = 1.2f;

    [Header("Drop de objetos")]
    [SerializeField] private GameObject prefabPocion;
    [SerializeField, Range(0f, 1f)] private float probabilidadDrop = 0.20f;

    [SerializeField] private GameObject prefabMoneda;
    [SerializeField, Range(0f, 1f)] private float probabilidadMoneda = 0.50f;
    [SerializeField] private int cantidadMonedas = 5;

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private EnemyAI enemyAI;
    private Animator animator;
    private Color colorOriginal;
    private bool estaMuerto = false;

    public event Action AlMorir;

    private void Awake()
    {
        vidaActual = vidaMaxima;
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        enemyAI = GetComponent<EnemyAI>();
        animator = GetComponent<Animator>();

        if (spriteRenderer != null)
            colorOriginal = spriteRenderer.color;
    }

    public void RecibirDano(int cantidad, Vector2 posicionAtacante)
    {
        if (estaMuerto) return;

        vidaActual -= cantidad;

        if (spriteRenderer != null)
        {
            StopCoroutine(nameof(EfectoParpadeo));
            StartCoroutine(nameof(EfectoParpadeo));
        }

        if (vidaActual <= 0)
        {
            Morir();
            return;
        }

        if (animator != null)
        {
            Vector2 diferencia = posicionAtacante - (Vector2)transform.position;

            if (diferencia.sqrMagnitude > 0.001f)
            {
                Vector2 dir = diferencia.normalized;
                animator.SetFloat("Horizontal", dir.x);
                animator.SetFloat("Vertical", dir.y);
            }

            animator.ResetTrigger("RecibirGolpe");
            animator.SetTrigger("RecibirGolpe");
        }

        if (rb != null)
        {
            Vector2 direccionEmpuje =
                ((Vector2)transform.position - posicionAtacante).normalized;

            StopCoroutine(nameof(AplicarEmpuje));
            StartCoroutine(nameof(AplicarEmpuje), direccionEmpuje);
        }
    }

    private IEnumerator EfectoParpadeo()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(duracionParpadeo);
        spriteRenderer.color = colorOriginal;
    }

    private IEnumerator AplicarEmpuje(Vector2 direccion)
    {
        if (enemyAI != null)
            enemyAI.estaAturdido = true;

        rb.linearVelocity = direccion * fuerzaEmpuje;

        yield return new WaitForSeconds(0.15f);

        rb.linearVelocity = Vector2.zero;

        if (enemyAI != null)
            enemyAI.estaAturdido = false;
    }

    private void SoltarPocion()
    {
        if (prefabPocion == null) return;

        if (UnityEngine.Random.value <= probabilidadDrop)
        {
            Instantiate(prefabPocion, transform.position, Quaternion.identity);
            Debug.Log("¡El enemigo ha soltado una poción!");
        }
    }

    public void SoltarPocionAlFinal()
    {
        Debug.Log("EVENTO DE MUERTE EJECUTADO");

        if (prefabPocion != null &&
            UnityEngine.Random.value <= probabilidadDrop)
        {
            Instantiate(prefabPocion, transform.position, Quaternion.identity);
            Debug.Log("¡Poción soltada!");
        }

        if (prefabMoneda != null &&
            UnityEngine.Random.value <= probabilidadMoneda)
        {
            int cantidadDrops = UnityEngine.Random.Range(1, 4);

            for (int i = 0; i < cantidadDrops; i++)
            {
                Vector2 posicion = (Vector2)transform.position +
                    UnityEngine.Random.insideUnitCircle * 0.3f;

                Instantiate(prefabMoneda, posicion, Quaternion.identity);
            }

            Debug.Log("¡Se han soltado " + cantidadDrops + " monedas!");
        }
        // Si es el jefe final, iniciar la transición de victoria.
        if (esJefeFinal)
        {
            VictoryMenu menuVictoria =
                FindFirstObjectByType<VictoryMenu>();

            if (menuVictoria != null)
            {
                menuVictoria.MostrarVictoria();
            }
            else
            {
                Debug.LogWarning("No se encuentra VictoryMenu en la escena.");
            }

            // No destruir todavía al jefe.
            // Se quedará visible en el suelo.
            return;
        }


        Destroy(gameObject);
    }

    private void Morir()
    {
        if (estaMuerto) return;

        estaMuerto = true;

        AlMorir?.Invoke();

        PlayerKillCounter contador =
            FindFirstObjectByType<PlayerKillCounter>();

        if (contador != null)
            contador.RegistrarEnemigoDerrotado();

        if (enemyAI != null)
            enemyAI.enabled = false;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        foreach (Collider2D col in GetComponentsInChildren<Collider2D>())
        {
            col.enabled = false;
        }

        if (animator != null)
        {
            animator.ResetTrigger("RecibirGolpe");
            animator.SetTrigger("Morir");
        }
    }
}
