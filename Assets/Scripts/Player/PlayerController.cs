
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float speed = 5f;

    [Header("Dash")]
    [SerializeField] private float dashSpeed = 12f;
    [SerializeField] private float dashDuration = 0.25f;
    [SerializeField] private float dashCooldown = 1f;

    private Rigidbody2D rb;
    private PlayerInput playerInput;
    private SpriteRenderer rbSprite;
    private Animator animator;
    private PlayerHealth playerHealth;

    private Vector2 movement;
    private Vector2 ultimaDireccion = Vector2.down;
    private Vector2 direccionDash;

    private bool estaHaciendoDash = false;
    private float tiempoDashRestante = 0f;
    private float tiempoRecarga = 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();
        rbSprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        playerHealth = GetComponent<PlayerHealth>();

        animator.SetFloat("Horizontal", 0f);
        animator.SetFloat("Vertical", -1f);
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
    }

    private void OnActionTriggered(InputAction.CallbackContext context)
    {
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
    }

    private void IniciarDash()
    {
        if (estaHaciendoDash || tiempoRecarga > 0f)
            return;

        if (EstaAtacando())
            return;

        // Dirección del dash
        if (movement.sqrMagnitude > 0.01f)
            direccionDash = movement.normalized;
        else
            direccionDash = ultimaDireccion.normalized;

        estaHaciendoDash = true;
        tiempoDashRestante = dashDuration;
        tiempoRecarga = dashCooldown;

        if (playerHealth != null)
            playerHealth.EstablecerInvencibilidadDash(true);

        animator.SetBool("Moviendo", false);
        animator.SetTrigger("Dash");
    }

    private void EjecutarAtaque()
    {
        if (estaHaciendoDash)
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

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (tiempoRecarga > 0f)
            tiempoRecarga -= Time.deltaTime;

        if (estaHaciendoDash)
        {
            tiempoDashRestante -= Time.deltaTime;

            if (tiempoDashRestante <= 0f)
                TerminarDash();

            return;
        }

        bool estaAtacando = EstaAtacando();

        if (movement.sqrMagnitude > 0.01f)
        {
            ultimaDireccion = movement.normalized;
        }

        bool estaMoviendo =
            movement.sqrMagnitude > 0.01f && !estaAtacando;

        animator.SetBool("Moviendo", estaMoviendo);

        if (estaMoviendo)
        {
            animator.SetFloat("Horizontal", movement.x);
            animator.SetFloat("Vertical", movement.y);
        }
    }

    private void FixedUpdate()
    {
        if (estaHaciendoDash)
        {
            rb.linearVelocity = direccionDash * dashSpeed;
            return;
        }

        if (EstaAtacando())
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = movement * speed;
    }

    private void TerminarDash()
    {
        estaHaciendoDash = false;
        tiempoDashRestante = 0f;

        if (playerHealth != null)
            playerHealth.EstablecerInvencibilidadDash(false);

        rb.linearVelocity = Vector2.zero;
    }

    private bool EstaAtacando()
    {
        AnimatorStateInfo estadoActual =
            animator.GetCurrentAnimatorStateInfo(0);

        return estadoActual.IsName("Attack1") ||
               estadoActual.IsName("Attack2");
    }
}
