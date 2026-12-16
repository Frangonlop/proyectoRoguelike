
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Estadísticas")]
    [SerializeField] private int vidaMaxima = 100;
    private int vidaActual;

    [Header("Barra de vida")]
    [SerializeField] private Image barraVida;

    [Header("Invencibilidad y Feedback")]
    [SerializeField] private float tiempoInvencible = 1f;
    [SerializeField] private float fuerzaEmpuje = 5f;
    [SerializeField] private float tiempoReinicio = 2f;

    private bool esInvencible = false;
    private bool invenciblePorDash = false;
    private bool estaMuerto = false;

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private Animator animator;
    private PlayerController playerController;

    public int VidaMaxima => vidaMaxima;
    public int VidaActual => vidaActual;

    [SerializeField] private DeathMenu deathMenu;

    private void Awake()
    {
        vidaActual = vidaMaxima;

        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        playerController = GetComponent<PlayerController>();

        ActualizarBarraVida();
    }

    private void ActualizarBarraVida()
    {
        if (barraVida != null)
            barraVida.fillAmount = (float)vidaActual / vidaMaxima;
    }

    private void GuardarVida()
    {
        if (GameSaveManager.Instance == null)
            return;

        var datos = GameSaveManager.Instance.saveData;

        datos.maxHealth = vidaMaxima;
        datos.currentHealth = vidaActual;

        GameSaveManager.Instance.GuardarPartida();
    }

    public void RecibirDano(int cantidad, Vector2 posicionAtacante)
    {
        RecibirDano(cantidad, posicionAtacante, fuerzaEmpuje);
    }

    public void RecibirDano(
        int cantidad,
        Vector2 posicionAtacante,
        float empujePersonalizado)
    {
        if (estaMuerto || esInvencible || invenciblePorDash)
            return;

        vidaActual -= cantidad;
        vidaActual = Mathf.Max(0, vidaActual);

        ActualizarBarraVida();
        GuardarVida();

        // Sonido al recibir daño.
        if (AudioManager.Instance != null)
            AudioManager.Instance.ReproducirDanoJugador();

        if (vidaActual <= 0)
        {
            Morir();
            return;
        }

        StartCoroutine(ActivarInvencibilidad());
        StartCoroutine(
            AplicarEmpuje(posicionAtacante, empujePersonalizado)
        );
    }

    public void EstablecerInvencibilidadDash(bool activar)
    {
        invenciblePorDash = activar;
    }

    private IEnumerator ActivarInvencibilidad()
    {
        esInvencible = true;

        float tiempoTranscurrido = 0f;

        while (tiempoTranscurrido < tiempoInvencible)
        {
            if (spriteRenderer != null)
                spriteRenderer.color = new Color(1f, 0.4f, 0.4f, 0.5f);

            yield return new WaitForSeconds(0.1f);

            if (spriteRenderer != null)
                spriteRenderer.color = Color.white;

            yield return new WaitForSeconds(0.1f);

            tiempoTranscurrido += 0.2f;
        }

        if (spriteRenderer != null)
            spriteRenderer.color = Color.white;

        esInvencible = false;
    }

    private IEnumerator AplicarEmpuje(
        Vector2 posicionAtacante,
        float fuerza)
    {
        if (playerController != null)
            playerController.enabled = false;

        if (rb != null)
        {
            Vector2 direccion =
                ((Vector2)transform.position - posicionAtacante).normalized;

            rb.linearVelocity = direccion * fuerza;

            yield return new WaitForSeconds(0.15f);

            rb.linearVelocity = Vector2.zero;
        }

        if (!estaMuerto && playerController != null)
            playerController.enabled = true;
    }

    private void Morir()
    {
        estaMuerto = true;

        // Cambiar a la musica de Game Over.
        if (MusicManager.Instance != null)
            MusicManager.Instance.ReproducirMusicaGameOver();

        float horizontal = 0f;

        if (animator != null)
            horizontal = animator.GetFloat("Horizontal");

        if (spriteRenderer != null)
            spriteRenderer.flipX = horizontal < -0.01f;

        if (playerController != null)
            playerController.enabled = false;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        if (animator != null)
            animator.SetTrigger("Morir");

        Invoke(nameof(ReiniciarNivel), tiempoReinicio);
    }
    public void Curar(int cantidad)
    {
        if (estaMuerto)
            return;

        vidaActual += cantidad;
        vidaActual = Mathf.Min(vidaActual, vidaMaxima);

        ActualizarBarraVida();
        GuardarVida();
    }

    public void UpgradeMaxHealth(int amount)
    {
        vidaMaxima += amount;
        vidaActual += amount;
        vidaActual = Mathf.Min(vidaActual, vidaMaxima);

        ActualizarBarraVida();
        GuardarVida();

        Debug.Log("Max health: " + vidaMaxima);
    }

    private void ReiniciarNivel()
    {
        // Solo se borra la partida normal.
        // El punto de control permanece guardado.
        if (GameSaveManager.Instance != null)
            GameSaveManager.Instance.BorrarPartida();

        Time.timeScale = 0f;

        if (deathMenu != null)
            deathMenu.MostrarPantallaMuerte();
    }

    public void CargarDatos(
        int vidaMaximaGuardada,
        int vidaActualGuardada)
    {
        vidaMaxima = vidaMaximaGuardada;

        vidaActual = Mathf.Clamp(
            vidaActualGuardada,
            0,
            vidaMaxima
        );

        ActualizarBarraVida();
    }
}
