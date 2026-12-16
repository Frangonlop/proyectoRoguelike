
using UnityEngine;

public enum TipoGema
{
    Azul,
    Roja,
    Verde
}

public class GemManager : MonoBehaviour
{
    [Header("Puerta final")]
    [SerializeField] private DoorSceneTransition puertaFinal;
    [SerializeField] private Animator animatorPuerta;

    [Header("Animación")]
    [SerializeField] private string triggerAbrirPuerta = "Abrir";

    private bool tieneAzul = false;
    private bool tieneRoja = false;
    private bool tieneVerde = false;

    private bool azulColocada = false;
    private bool rojaColocada = false;
    private bool verdeColocada = false;

    private int gemasColocadas = 0;
    private const int TOTAL_GEMAS = 3;

    private void Start()
    {
        if (puertaFinal != null)
            puertaFinal.enabled = false;
    }

    public bool RecogerGema(TipoGema tipo)
    {
        switch (tipo)
        {
            case TipoGema.Azul:
                if (tieneAzul || azulColocada) return false;
                tieneAzul = true;
                break;

            case TipoGema.Roja:
                if (tieneRoja || rojaColocada) return false;
                tieneRoja = true;
                break;

            case TipoGema.Verde:
                if (tieneVerde || verdeColocada) return false;
                tieneVerde = true;
                break;
        }

        Debug.Log("Gema recogida: " + tipo);
        return true;
    }

    public bool ColocarGema(TipoGema tipo)
    {
        switch (tipo)
        {
            case TipoGema.Azul:
                if (!tieneAzul || azulColocada) return false;
                tieneAzul = false;
                azulColocada = true;
                break;

            case TipoGema.Roja:
                if (!tieneRoja || rojaColocada) return false;
                tieneRoja = false;
                rojaColocada = true;
                break;

            case TipoGema.Verde:
                if (!tieneVerde || verdeColocada) return false;
                tieneVerde = false;
                verdeColocada = true;
                break;
        }

        gemasColocadas++;

        Debug.Log("Gema colocada: " + tipo);

        if (gemasColocadas >= TOTAL_GEMAS)
            AbrirPuerta();

        return true;
    }

    private void AbrirPuerta()
    {
        Debug.Log("¡Las tres gemas están colocadas!");

        if (animatorPuerta != null)
            animatorPuerta.SetTrigger(triggerAbrirPuerta);

        if (puertaFinal != null)
            puertaFinal.enabled = true;
    }
}
