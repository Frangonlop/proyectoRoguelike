
using UnityEngine;

public class HomingProjectile : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float velocidad = 4f;
    [SerializeField] private float tiempoVida = 8f;

    [Header("Rotación")]
    [SerializeField] private float velocidadRotacion = 360f;

    [Header("Daño")]
    [SerializeField] private int dano = 1;

    private Transform jugador;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        GameObject objetoJugador = GameObject.FindGameObjectWithTag("Player");

        if (objetoJugador != null)
            jugador = objetoJugador.transform;

        Destroy(gameObject, tiempoVida);
    }

    private void Update()
    {
        transform.Rotate(0f, 0f, velocidadRotacion * Time.deltaTime);
    }

    private void FixedUpdate()
    {
        if (jugador == null || rb == null) return;

        Vector2 direccion =
            ((Vector2)jugador.position - rb.position).normalized;

        rb.MovePosition(
            rb.position + direccion * velocidad * Time.fixedDeltaTime
        );
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerHealth vidaJugador =
                collision.GetComponent<PlayerHealth>();

            if (vidaJugador == null)
                vidaJugador = collision.GetComponentInParent<PlayerHealth>();

            if (vidaJugador != null)
            {
                vidaJugador.RecibirDano(dano, transform.position);
            }
            Destroy(gameObject);
        }
    }

    public void DestruirEsfera()
    {
        Destroy(gameObject);
    }
}
