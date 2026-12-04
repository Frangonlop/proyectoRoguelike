
using System.Collections;
using UnityEngine;

public class MenuTransition : MonoBehaviour
{
    [Header("Pantallas")]
    [SerializeField] private CanvasGroup pantallaPrincipal;
    [SerializeField] private CanvasGroup panelOpciones;

    [Header("Transicion")]
    [SerializeField] private float duracion = 0.4f;

    private bool cambiandoPantalla = false;

    private void Start()
    {
        pantallaPrincipal.alpha = 1f;
        pantallaPrincipal.interactable = true;
        pantallaPrincipal.blocksRaycasts = true;

        panelOpciones.alpha = 0f;
        panelOpciones.interactable = false;
        panelOpciones.blocksRaycasts = false;
    }

    public void AbrirOpciones()
    {
        if (!cambiandoPantalla)
            StartCoroutine(CambiarPantalla(
                pantallaPrincipal, panelOpciones));
    }

    public void VolverAlMenu()
    {
        if (!cambiandoPantalla)
            StartCoroutine(CambiarPantalla(
                panelOpciones, pantallaPrincipal));
    }

    private IEnumerator CambiarPantalla(
        CanvasGroup pantallaActual,
        CanvasGroup pantallaNueva)
    {
        cambiandoPantalla = true;

        pantallaNueva.gameObject.SetActive(true);
        pantallaNueva.alpha = 0f;
        pantallaNueva.interactable = false;
        pantallaNueva.blocksRaycasts = false;

        float tiempo = 0f;

        while (tiempo < duracion)
        {
            tiempo += Time.unscaledDeltaTime;
            float progreso = Mathf.Clamp01(tiempo / duracion);

            pantallaActual.alpha = 1f - progreso;
            pantallaNueva.alpha = progreso;

            yield return null;
        }

        pantallaActual.alpha = 0f;
        pantallaActual.interactable = false;
        pantallaActual.blocksRaycasts = false;
        pantallaActual.gameObject.SetActive(false);

        pantallaNueva.alpha = 1f;
        pantallaNueva.interactable = true;
        pantallaNueva.blocksRaycasts = true;

        cambiandoPantalla = false;
    }
}
