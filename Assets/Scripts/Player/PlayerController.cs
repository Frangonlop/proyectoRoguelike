using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 5f;

    private Rigidbody2D rb;
    private PlayerInput playerInput;
    private SpriteRenderer rbSprite;
    private Animator animator;

    private Vector2 movement;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();
        rbSprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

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
    }

    private void EjecutarAtaque()
    {
        AnimatorStateInfo estadoActual = animator.GetCurrentAnimatorStateInfo(0);

        // Si ya está ejecutando el segundo golpe, ignoramos pulsaciones extra
        if (estadoActual.IsName("Attack2"))
        {
            return;
        }

        // Si está en mitad del primer golpe, encadenamos el segundo
        if (estadoActual.IsName("Attack1"))
        {
            animator.SetTrigger("Attack2");
        }
        // Si está quieto o corriendo, iniciamos el primer golpe
        else
        {
            animator.ResetTrigger("Attack2");
            animator.SetTrigger("Attack1");
        }
    }

    private void Update()
    {
        // Si el juego está pausado, no actualizamos la dirección
        if (Time.timeScale == 0f)
            return;

        bool estaAtacando = EstaAtacando();

        bool estaMoviendo = movement.sqrMagnitude > 0.01f && !estaAtacando;
        animator.SetBool("Moviendo", estaMoviendo);

        if (estaMoviendo)
        {
            animator.SetFloat("Horizontal", movement.x);
            animator.SetFloat("Vertical", movement.y);
        }
    }

    private void FixedUpdate()
    {
        // Si está atacando, frenamos el movimiento para que clave los pies en el suelo
        if (EstaAtacando())
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = movement * speed;
    }

    private bool EstaAtacando()
    {
        AnimatorStateInfo estadoActual = animator.GetCurrentAnimatorStateInfo(0);
        return estadoActual.IsName("Attack1") || estadoActual.IsName("Attack2");
    }
}
