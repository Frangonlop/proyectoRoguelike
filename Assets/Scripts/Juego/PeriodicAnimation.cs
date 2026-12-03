
using UnityEngine;
using System.Collections;

public class PeriodicAnimation : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] private float tiempoEntreAnimaciones = 8f;

    private Animator animator;

    private void Start()
    {
        animator = GetComponent<Animator>();
        StartCoroutine(ReproducirAnimacion());
    }

    private IEnumerator ReproducirAnimacion()
    {
        while (true)
        {
            yield return new WaitForSeconds(tiempoEntreAnimaciones);

            animator.SetTrigger("Accion");
        }
    }
}
