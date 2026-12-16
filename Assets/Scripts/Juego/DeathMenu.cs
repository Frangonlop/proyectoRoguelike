
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathMenu : MonoBehaviour
{
    [SerializeField] private GameObject deathPanel;

    public void MostrarPantallaMuerte()
    {
        deathPanel.SetActive(true);
    }

    public void VolverAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void CargarUltimoPuntoControl()
    {
        if (GameSaveManager.Instance == null)
        {
            Debug.LogError("No se encuentra GameSaveManager.");
            return;
        }

        // Guardamos el índice de la escena actual.
        int escenaActual = SceneManager.GetActiveScene().buildIndex;

        // Restauramos los datos del punto de control.
        bool cargado = GameSaveManager.Instance.CargarPuntoControl();

        if (!cargado)
        {
            Debug.LogWarning("No existe ningún punto de control guardado.");
            return;
        }

        // Recuperamos el tiempo y reiniciamos la misma escena.
        Time.timeScale = 1f;
        SceneManager.LoadScene(escenaActual);
    }
}
