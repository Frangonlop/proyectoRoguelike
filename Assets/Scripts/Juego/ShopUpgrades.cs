
using UnityEngine;
using TMPro;

public class ShopUpgrades : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerCoins playerCoins;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private SwordHitbox swordHitbox;

    [Header("UI")]
    [SerializeField] private TMP_Text healthPriceText;
    [SerializeField] private TMP_Text damagePriceText;

    [Header("Health Upgrade")]
    [SerializeField] private int healthPrice = 100;
    [SerializeField] private int healthAmount = 20;
    [SerializeField] private int healthPriceIncrease = 50;
    [SerializeField] private int maxHealthPurchases = 4;

    [Header("Damage Upgrade")]
    [SerializeField] private int damagePrice = 100;
    [SerializeField] private int damageAmount = 5;
    [SerializeField] private int damagePriceIncrease = 50;
    [SerializeField] private int maxDamagePurchases = 4;

    private int currentHealthPrice;
    private int currentDamagePrice;

    private int healthPurchases = 0;
    private int damagePurchases = 0;

    private void Start()
    {
        currentHealthPrice = healthPrice;
        currentDamagePrice = damagePrice;

        ActualizarPrecioVida();
        ActualizarPrecioDano();
    }

    public void BuyMaxHealth()
    {
        if (healthPurchases >= maxHealthPurchases)
            return;

        if (playerCoins == null || playerHealth == null)
            return;

        if (playerCoins.SpendCoins(currentHealthPrice))
        {
            playerHealth.UpgradeMaxHealth(healthAmount);
            healthPurchases++;

            if (healthPurchases < maxHealthPurchases)
                currentHealthPrice += healthPriceIncrease;

            ActualizarPrecioVida();

            if (GameSaveManager.Instance != null)
            {
                var datos = GameSaveManager.Instance.saveData;

                datos.maxHealth = playerHealth.VidaMaxima;
                datos.currentHealth = playerHealth.VidaActual;
                datos.healthUpgrades = healthPurchases;

                GameSaveManager.Instance.GuardarPartida();
            }
        }
        else
        {
            Debug.Log("¡No tienes suficientes monedas!");
        }
    }

    public void BuyDamage()
    {
        if (damagePurchases >= maxDamagePurchases)
            return;

        if (playerCoins == null || swordHitbox == null)
            return;

        if (playerCoins.SpendCoins(currentDamagePrice))
        {
            swordHitbox.UpgradeDamage(damageAmount);
            damagePurchases++;

            if (damagePurchases < maxDamagePurchases)
                currentDamagePrice += damagePriceIncrease;

            ActualizarPrecioDano();

            if (GameSaveManager.Instance != null)
            {
                var datos = GameSaveManager.Instance.saveData;

                datos.swordDamage = swordHitbox.Dano;
                datos.damageUpgrades = damagePurchases;

                GameSaveManager.Instance.GuardarPartida();
            }
            Debug.Log("¡Mejora de daño comprada!");
        }
        else
        {
            Debug.Log("¡No tienes suficientes monedas!");
        }
    }

    private void ActualizarPrecioVida()
    {
        if (healthPriceText == null) return;

        healthPriceText.text = healthPurchases >= maxHealthPurchases
            ? "AGOTADO"
            : currentHealthPrice + " monedas";
    }

    private void ActualizarPrecioDano()
    {
        if (damagePriceText == null) return;

        damagePriceText.text = damagePurchases >= maxDamagePurchases
            ? "AGOTADO"
            : currentDamagePrice + " monedas";
    }

    public void CargarMejoras(int comprasVida, int comprasDano)
    {
        healthPurchases = Mathf.Clamp(comprasVida, 0, maxHealthPurchases);
        damagePurchases = Mathf.Clamp(comprasDano, 0, maxDamagePurchases);

        currentHealthPrice = healthPrice + healthPurchases * healthPriceIncrease;
        currentDamagePrice = damagePrice + damagePurchases * damagePriceIncrease;

        ActualizarPrecioVida();
        ActualizarPrecioDano();
    }
}
