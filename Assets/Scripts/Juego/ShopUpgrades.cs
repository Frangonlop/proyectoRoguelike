
using UnityEngine;
using TMPro;

public class ShopUpgrades : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerCoins playerCoins;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private SwordHitbox swordHitbox;
    [SerializeField] private PlayerController playerController;

    [Header("UI")]
    [SerializeField] private TMP_Text healthPriceText;
    [SerializeField] private TMP_Text damagePriceText;
    [SerializeField] private TMP_Text speedPriceText;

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

    [Header("Wind Boots Upgrade")]
    [SerializeField] private int speedPrice = 150;
    [SerializeField] private int speedPriceIncrease = 50;
    [SerializeField] private float speedIncrease = 0.10f;
    [SerializeField] private int maxSpeedPurchases = 3;

    [Header("Shop Buttons")]
    [SerializeField] private GameObject healthBuyButton;
    [SerializeField] private GameObject damageBuyButton;
    [SerializeField] private GameObject speedBuyButton;

    private int currentHealthPrice;
    private int currentDamagePrice;
    private int currentSpeedPrice;

    private int healthPurchases = 0;
    private int damagePurchases = 0;
    private int speedPurchases = 0;

    private void Start()
    {
        currentHealthPrice = healthPrice;
        currentDamagePrice = damagePrice;
        currentSpeedPrice = speedPrice;

        ActualizarPrecioVida();
        ActualizarPrecioDano();
        ActualizarPrecioVelocidad();

        ActualizarBotonesCompra();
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
            ActualizarBotonesCompra();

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
            ActualizarBotonesCompra();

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

    public void BuyWindBoots()
    {
        if (speedPurchases >= maxSpeedPurchases)
            return;

        if (playerCoins == null || playerController == null)
            return;

        if (playerCoins.SpendCoins(currentSpeedPrice))
        {
            speedPurchases++;

            playerController.AplicarNivelBotas(
                speedPurchases,
                speedIncrease
            );

            if (speedPurchases < maxSpeedPurchases)
                currentSpeedPrice += speedPriceIncrease;

            if (GameSaveManager.Instance != null)
            {
                GameSaveManager.Instance.saveData.speedUpgrades = speedPurchases;
                GameSaveManager.Instance.GuardarPartida();
            }

            ActualizarPrecioVelocidad();
            ActualizarBotonesCompra();

            Debug.Log("¡Botas del Viento nivel " +
                      speedPurchases + " compradas!");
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

    private void ActualizarPrecioVelocidad()
    {
        if (speedPriceText == null) return;

        speedPriceText.text = speedPurchases >= maxSpeedPurchases
            ? "AGOTADO"
            : currentSpeedPrice + " monedas";
    }

    public void CargarMejoras(int comprasVida, int comprasDano)
    {
        CargarMejoras(comprasVida, comprasDano, 0);
    }

    public void CargarMejoras(
        int comprasVida,
        int comprasDano,
        int comprasVelocidad)
    {
        healthPurchases = Mathf.Clamp(
            comprasVida, 0, maxHealthPurchases);

        damagePurchases = Mathf.Clamp(
            comprasDano, 0, maxDamagePurchases);

        speedPurchases = Mathf.Clamp(
            comprasVelocidad, 0, maxSpeedPurchases);

        currentHealthPrice =
            healthPrice + healthPurchases * healthPriceIncrease;

        currentDamagePrice =
            damagePrice + damagePurchases * damagePriceIncrease;

        currentSpeedPrice =
            speedPrice + speedPurchases * speedPriceIncrease;

        if (playerController != null)
        {
            playerController.AplicarNivelBotas(
                speedPurchases,
                speedIncrease
            );
        }

        ActualizarPrecioVida();
        ActualizarPrecioDano();
        ActualizarPrecioVelocidad();
        ActualizarBotonesCompra();
    }
    private void ActualizarBotonesCompra()
    {
        if (healthBuyButton != null)
            healthBuyButton.SetActive(healthPurchases < maxHealthPurchases);

        if (damageBuyButton != null)
            damageBuyButton.SetActive(damagePurchases < maxDamagePurchases);

        if (speedBuyButton != null)
            speedBuyButton.SetActive(speedPurchases < maxSpeedPurchases);
    }
}
