
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class VictoryMenu : MonoBehaviour
{
    [Header("Interfaz")]
    [SerializeField] private GameObject panelVictoria;
    [SerializeField] private Image imagenFundido;

    [Header("Transición")]
    [SerializeField] private float esperaAntesDeTransicion = 1.5f;
    [SerializeField] private float duracionFundido = 1f;
    [SerializeField] private float duracionEntradaMenu = 0.4f;

    [Header("Configuración")]
    [SerializeField] private string escenaMenuPrincipal = "MainMenu";

    private bool victoriaMostrada = false;
    private CanvasGroup canvasGroup;

    private void Start()
    {
        if (panelVictoria != null)
        {
            panelVictoria.SetActive(false);

            canvasGroup = panelVictoria.GetComponent<CanvasGroup>();

            if (canvasGroup == null)
                canvasGroup = panelVictoria.AddComponent<CanvasGroup>();
        }

        if (imagenFundido != null)
        {
            Color color = imagenFundido.color;
            color.a = 0f;
            imagenFundido.color = color;
            imagenFundido.gameObject.SetActive(false);
        }
    }

    public void MostrarVictoria()
    {
        if (victoriaMostrada)
            return;

        victoriaMostrada = true;

        StartCoroutine(TransicionVictoria());
    }

    private IEnumerator TransicionVictoria()
    {
        // Esperar 3 segundos sin bloquear al jugador.
        yield return new WaitForSecondsRealtime(esperaAntesDeTransicion);

        // Ahora sí, bloquear al jugador.
        PlayerController jugador =
            FindFirstObjectByType<PlayerController>();

        if (jugador != null)
            jugador.BloquearControles(true);

        // Fundido oscuro.
        if (imagenFundido != null)
        {
            imagenFundido.gameObject.SetActive(true);

            Color color = imagenFundido.color;
            color.a = 0f;
            imagenFundido.color = color;

            float tiempo = 0f;

            while (tiempo < duracionFundido)
            {
                tiempo += Time.unscaledDeltaTime;

                color.a = Mathf.Lerp(
                    0f,
                    1f,
                    tiempo / duracionFundido
                );

                imagenFundido.color = color;

                yield return null;
            }

            color.a = 1f;
            imagenFundido.color = color;
        }

        // Mostrar el menú.
        if (panelVictoria != null)
        {
            panelVictoria.SetActive(true);
            canvasGroup.alpha = 0f;

            float tiempo = 0f;

            while (tiempo < duracionEntradaMenu)
            {
                tiempo += Time.unscaledDeltaTime;

                canvasGroup.alpha = Mathf.Lerp(
                    0f,
                    1f,
                    tiempo / duracionEntradaMenu
                );

                yield return null;
            }

            canvasGroup.alpha = 1f;
        }

        Debug.Log("¡VICTORIA! Has derrotado al jefe final.");
    

        // Mostrar el menú.
        if (panelVictoria != null)
        {
            panelVictoria.SetActive(true);
            canvasGroup.alpha = 0f;

            float tiempo = 0f;

            while (tiempo < duracionEntradaMenu)
            {
                tiempo += Time.unscaledDeltaTime;

                canvasGroup.alpha = Mathf.Lerp(
                    0f,
                    1f,
                    tiempo / duracionEntradaMenu
                );

                yield return null;
            }

            canvasGroup.alpha = 1f;
        }

        Debug.Log("¡VICTORIA! Has derrotado al jefe final.");
    }

    public void VolverAlMenuPrincipal()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(escenaMenuPrincipal);
    }

    public void SalirDelJuego()
    {
        Time.timeScale = 1f;
        Application.Quit();
    }
}
