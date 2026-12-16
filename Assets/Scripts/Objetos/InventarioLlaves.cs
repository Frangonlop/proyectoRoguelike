
using UnityEngine;

public class InventarioLlaves : MonoBehaviour
{
    [Header("Inventario")]
    [SerializeField] private int llaves = 0;

    public int Llaves
    {
        get { return llaves; }
    }

    public void AnadirLlave()
    {
        llaves++;
        Debug.Log("Llaves recogidas: " + llaves);
    }

    public bool UsarLlave()
    {
        if (llaves <= 0)
        {
            Debug.Log("No tienes llaves.");
            return false;
        }

        llaves--;
        Debug.Log("Llaves restantes: " + llaves);
        return true;
    }
}
