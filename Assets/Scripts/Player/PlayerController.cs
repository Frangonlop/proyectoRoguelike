
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float speed = 5f;

    [Header("Dash")]
    [SerializeField] private float dashSpeed = 12f;
    [SerializeField] private float dashDuration = 0.25f;
    [SerializeField] private float dashCooldown = 1f;

    [Header("Estamina")]
    [SerializeField] private float estaminaMaxima = 100f;
    [SerializeField] private float costeDash = 25f;
    [SerializeField] private float regeneracionEstamina = 20f;
    [SerializeField] private Image barraEstamina;

    [Header("Parry")]
    [SerializeField] private int danoParry = 20;
    [SerializeField] private float cooldownParry = 0.5f;
    [SerializeField] private float duracionParry = 0.55f;

    [Header("Efectos del Parry")]
    [SerializeField] private float duracionHitStop = 0.08f;
    [SerializeField] private GameObject efectoParryPrefab;

    private float tiempoParryRestante = 0f;

    private float estaminaActual;
    private float velocidadBase;

    private Rigidbody2D rb;
    private PlayerInput playerInput;
    private Animator animator;
    private PlayerHealth playerHealth;

    private Vector2 movement;
    private Vector2 ultimaDireccion = Vector2.down;
    private Vector2 direccionDash;

    private bool estaHaciendoDash = false;
    private float tiempoDashRestante = 0f;
    private float tiempoRecarga = 0f;

    private bool estaHaciendoParry = false;
    private bool ventanaParryActiva = false;
    private bool parryYaAcertado = false;
    private float tiempoRecargaParry = 0f;

    // NUEVO: bloqueo de controles durante los menús.
    private bool controlesBloqueados = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();
        animator = GetComponent<Animator>();
        playerHealth = GetComponent<PlayerHealth>();

        velocidadBase = speed;
        estaminaActual = estaminaMaxima;

        animator.SetFloat("Horizontal", 0f);
        animator.SetFloat("Vertical", -1f);

        ActualizarBarraEstamina();
    }

    private void OnEnable()
    {
        if (playerInput != null)
            playerInput.onActionTriggered += OnActionTriggered;
    }

    private void OnDisable()
    {
        if (playerInput != null)
            playerInput.onActionTriggered -= OnActionTriggered;

        if (playerHealth != null)
            playerHealth.EstablecerInvencibilidadDash(false);

        ventanaParryActiva = false;
        estaHaciendoParry = false;
    }

    // NUEVO: permite bloquear y desbloquear los controles desde otros scripts.
    public void BloquearControles(bool bloquear)
    {
        controlesBloqueados = bloquear;

        if (bloquear)
        {
            movement = Vector2.zero;

            if (rb != null)
                rb.linearVelocity = Vector2.zero;

            if (estaHaciendoDash)
                TerminarDash();

            if (estaHaciendoParry)
                TerminarParry();

            if (animator != null)
                animator.SetBool("Moviendo", false);
        }
    }

    private void OnActionTriggered(InputAction.CallbackContext context)
    {
        // Si hay un menú abierto, ignoramos todas las acciones del jugador.
        if (controlesBloqueados)
            return;

        if (context.action.name == "Move")
        {
            movement = context.ReadValue<Vector2>();
        }
        else if (context.action.name == "Attack" && context.performed)
        {
            EjecutarAtaque();
        }
        else if (context.action.name == "Dash" && context.performed)
        {
            IniciarDash();
        }
        else if (context.action.name == "Parry" && context.performed)
        {
            IniciarParry();
        }
    }

    // -------------------------
    // SONIDOS DEL JUGADOR
    // -------------------------

    public void SonidoGolpeEspada()
    {
        if (controlesBloqueados)
            return;

        if (AudioManager.Instance != null)
            AudioManager.Instance.ReproducirGolpeEspada();
    }

    public void SonidoPasos()
    {
        if (estaHaciendoDash || estaHaciendoParry || controlesBloqueados)
            return;

        if (AudioManager.Instance != null)
            AudioManager.Instance.ReproducirPasos();
    }

    // -------------------------
    // DASH
    // -------------------------

    private void IniciarDash()
    {
        if (controlesBloqueados)
            return;

        if (estaHaciendoDash || estaHaciendoParry || tiempoRecarga > 0f)
            return;

        if (EstaAtacando())
            return;

        if (estaminaActual < costeDash)
            return;

        if (movement.sqrMagnitude > 0.01f)
            direccionDash = movement.normalized;
        else
            direccionDash = ultimaDireccion.normalized;

        estaminaActual -= costeDash;
        estaminaActual = Mathf.Max(0f, estaminaActual);

        ActualizarBarraEstamina();

        estaHaciendoDash = true;
        tiempoDashRestante = dashDuration;
        tiempoRecarga = dashCooldown;

        if (playerHealth != null)
            playerHealth.EstablecerInvencibilidadDash(true);

        if (AudioManager.Instance != null)
            AudioManager.Instance.ReproducirDash();

        animator.SetBool("Moviendo", false);
        animator.SetTrigger("Dash");
    }

    private void TerminarDash()
    {
        estaHaciendoDash = false;
        tiempoDashRestante = 0f;

        if (playerHealth != null)
            playerHealth.EstablecerInvencibilidadDash(false);

        if (rb != null)
            rb.linearVelocity = Vector2.zero;
    }

    // -------------------------
    // PARRY
    // -------------------------

    private void IniciarParry()
    {
        if (controlesBloqueados)
            return;

        if (estaHaciendoDash || estaHaciendoParry)
            return;

        if (EstaAtacando() || tiempoRecargaParry > 0f)
            return;

        estaHaciendoParry = true;
        ventanaParryActiva = false;
        parryYaAcertado = false;

        tiempoRecargaParry = cooldownParry;
        tiempoParryRestante = duracionParry;

        animator.SetBool("Moviendo", false);
        animator.SetTrigger("Parry");
    }

    public void AbrirVentanaParry()
    {
        if (!estaHaciendoParry || controlesBloqueados)
            return;

        ventanaParryActiva = true;
        parryYaAcertado = false;
    }

    public void CerrarVentanaParry()
    {
        ventanaParryActiva = false;
    }

    public void TerminarParry()
    {
        ventanaParryActiva = false;
        estaHaciendoParry = false;
        tiempoParryRestante = 0f;

        movement = Vector2.zero;

        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        if (animator != null)
            animator.SetBool("Moviendo", false);
    }

    public bool IntentarParry(EnemyHealth enemigo)
    {
        if (!ventanaParryActiva || parryYaAcertado || enemigo == null)
            return false;

        parryYaAcertado = true;

        enemigo.RecibirDano(danoParry, transform.position);

        Vector3 puntoImpacto = Vector3.Lerp(
            transform.position,
            enemigo.transform.position,
            0.5f
        );

        if (efectoParryPrefab != null)
        {
            Instantiate(
                efectoParryPrefab,
                puntoImpacto,
                Quaternion.identity
            );
        }

        if (AudioManager.Instance != null)
            AudioManager.Instance.ReproducirParry();

        StartCoroutine(HitStop());

        Debug.Log("¡PARRY PERFECTO!");

        return true;
    }

    private IEnumerator HitStop()
    {
        float escalaAnterior = Time.timeScale;

        Time.timeScale = 0f;

        yield return new WaitForSecondsRealtime(duracionHitStop);

        Time.timeScale = escalaAnterior;
    }

    // -------------------------
    // ATAQUE
    // -------------------------

    private void EjecutarAtaque()
    {
        if (controlesBloqueados)
            return;

        if (estaHaciendoDash || estaHaciendoParry)
            return;

        AnimatorStateInfo estadoActual =
            animator.GetCurrentAnimatorStateInfo(0);

        if (estadoActual.IsName("Attack2"))
            return;

        if (estadoActual.IsName("Attack1"))
        {
            animator.SetTrigger("Attack2");
        }
        else
        {
            animator.ResetTrigger("Attack2");
            animator.SetTrigger("Attack1");
        }
    }

    // -------------------------
    // UPDATE
    // -------------------------

    private void Update()
    {
        if (controlesBloqueados || Time.timeScale == 0f)
            return;

        if (tiempoRecarga > 0f)
            tiempoRecarga -= Time.deltaTime;

        if (tiempoRecargaParry > 0f)
            tiempoRecargaParry -= Time.deltaTime;

        if (!estaHaciendoDash && estaminaActual < estaminaMaxima)
        {
            estaminaActual += regeneracionEstamina * Time.deltaTime;
            estaminaActual = Mathf.Min(estaminaActual, estaminaMaxima);

            ActualizarBarraEstamina();
        }

        if (estaHaciendoDash)
        {
            tiempoDashRestante -= Time.deltaTime;

            if (tiempoDashRestante <= 0f)
                TerminarDash();

            return;
        }

        if (estaHaciendoParry)
        {
            tiempoParryRestante -= Time.deltaTime;

            if (tiempoParryRestante <= 0f)
                TerminarParry();

            if (estaHaciendoParry)
                return;
        }

        bool estaAtacando = EstaAtacando();

        if (movement.sqrMagnitude > 0.01f)
            ultimaDireccion = movement.normalized;

        bool estaMoviendo =
            movement.sqrMagnitude > 0.01f && !estaAtacando;

        animator.SetBool("Moviendo", estaMoviendo);

        if (estaMoviendo)
        {
            animator.SetFloat("Horizontal", movement.x);
            animator.SetFloat("Vertical", movement.y);
        }
    }

    // -------------------------
    // FÍSICAS
    // -------------------------

    private void FixedUpdate()
    {
        if (controlesBloqueados)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (estaHaciendoDash)
        {
            rb.linearVelocity = direccionDash * dashSpeed;
            return;
        }

        if (estaHaciendoParry || EstaAtacando())
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = movement * speed;
    }

    // -------------------------
    // ESTAMINA
    // -------------------------

    private void ActualizarBarraEstamina()
    {
        if (barraEstamina != null)
        {
            barraEstamina.fillAmount =
                estaminaActual / estaminaMaxima;
        }
    }

    private bool EstaAtacando()
    {
        AnimatorStateInfo estadoActual =
            animator.GetCurrentAnimatorStateInfo(0);

        return estadoActual.IsName("Attack1") ||
               estadoActual.IsName("Attack2");
    }

    // -------------------------
    // MEJORAS
    // -------------------------

    public void AplicarNivelBotas(int nivel, float porcentajePorNivel)
    {
        speed = velocidadBase * (1f + nivel * porcentajePorNivel);

        Debug.Log("Nivel de botas: " + nivel +
                  " | Velocidad actual: " + speed);
    }
}
