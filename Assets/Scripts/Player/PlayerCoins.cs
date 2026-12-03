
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
        ActualizarTextoMonedas();
    }

    public bool SpendCoins(int amount)
    {
        if (coins < amount)
            return false;

        coins -= amount;
        ActualizarTextoMonedas();

        return true;
    }

    public void AddCoins(int amount)
    {
        coins += amount;
        ActualizarTextoMonedas();
    }

    private void ActualizarTextoMonedas()
    {
        if (coinsText != null)
        {
            coinsText.text = coins.ToString();
        }
    }
}
