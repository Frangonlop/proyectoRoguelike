
using UnityEngine;
using TMPro;

public class PlayerCoins : MonoBehaviour
{
    [Header("Monedas")]
    [SerializeField] private int coins = 0;

    [Header("Interfaz")]
    [SerializeField] private TMP_Text coinsText;

    public int Coins => coins;

    private void Start()
    {
        if (GameSaveManager.Instance != null)
        {
            CargarMonedas(
                GameSaveManager.Instance.saveData.coins
            );
        }

        ActualizarTextoMonedas();
    }

    public void CargarMonedas(int cantidad)
    {
        coins = cantidad;
        ActualizarTextoMonedas();
    }

    public bool SpendCoins(int amount)
    {
        if (coins < amount)
            return false;

        coins -= amount;

        ActualizarTextoMonedas();
        GuardarMonedas();

        return true;
    }

    public void AddCoins(int amount)
    {
        coins += amount;

        ActualizarTextoMonedas();
        GuardarMonedas();
    }

    private void ActualizarTextoMonedas()
    {
        if (coinsText != null)
            coinsText.text = coins.ToString();
    }

    private void GuardarMonedas()
    {
        if (GameSaveManager.Instance != null)
        {
            GameSaveManager.Instance.saveData.coins = coins;
            GameSaveManager.Instance.GuardarPartida();
        }
    }
}
