using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement; // Necesario si quieres reiniciar la escena al morir

public class PlayerHealth : MonoBehaviour
{
    [Header("Estadísticas")]
    [SerializeField] private int vidaMaxima = 100;
    private int vidaActual;

    [Header("Invencibilidad y Feedback")]
    [SerializeField] private float tiempoInvencible = 1f;
    [SerializeField] private float fuerzaEmpuje = 5f;
    [SerializeField] private float tiempoReinicio = 2f;

    private bool esInvencible = false;
    private bool estaMuerto = false;

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private Animator animator;
    private PlayerController playerController;

    private void Awake()
    {
        vidaActual = vidaMaxima;
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        playerController = GetComponent<PlayerController>();
    }

    public void RecibirDano(int cantidad, Vector2 posicionAtacante)
    {
        // Si ya está muerto o acaba de recibir un golpe, ignoramos el daño
        if (estaMuerto || esInvencible) return;

        vidaActual -= cantidad;
        Debug.Log("Vida del Player: " + vidaActual + " / " + vidaMaxima);

        if (vidaActual <= 0)
        {
            vidaActual = 0;
            Morir();
            return;
        }

        // Activamos invencibilidad temporal, parpadeo y empuje
        StartCoroutine(ActivarInvencibilidad());
        StartCoroutine(AplicarEmpuje(posicionAtacante));
    }

    private IEnumerator ActivarInvencibilidad()
    {
        esInvencible = true;

        // Parpadeo de transparencia durante el tiempo de invencibilidad
        float tiempoTranscurrido = 0f;
        while (tiempoTranscurrido < tiempoInvencible)
        {
            if (spriteRenderer != null)
                spriteRenderer.color = new Color(1f, 0.4f, 0.4f, 0.5f); // Rojo semitransparente

            yield return new WaitForSeconds(0.1f);

            if (spriteRenderer != null)
                spriteRenderer.color = Color.white;

            yield return new WaitForSeconds(0.1f);
            tiempoTranscurrido += 0.2f;
        }

        if (spriteRenderer != null) spriteRenderer.color = Color.white;
        esInvencible = false;
    }

    private IEnumerator AplicarEmpuje(Vector2 posicionAtacante)
    {
        // Desactivamos brevemente el control para que el empuje se note
        if (playerController != null) playerController.enabled = false;

        if (rb != null)
        {
            Vector2 direccion = ((Vector2)transform.position - posicionAtacante).normalized;
            rb.linearVelocity = direccion * fuerzaEmpuje;
            yield return new WaitForSeconds(0.15f);
            rb.linearVelocity = Vector2.zero;
        }

        if (!estaMuerto && playerController != null)
            playerController.enabled = true;
    }

    private void Morir()
    {
        estaMuerto = true;

        // Apagamos el control y frenamos al personaje
        if (playerController != null) playerController.enabled = false;
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        // Si tienes animación de muerte en el Animator del Player, la lanza
        if (animator != null)
        {
            animator.SetTrigger("Morir");
        }

        // Reinicia el nivel actual tras unos segundos
        Invoke(nameof(ReiniciarNivel), tiempoReinicio);
    }

    private void ReiniciarNivel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
