
using UnityEngine;

public class PlayerSaveLoader : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerCoins playerCoins;
    [SerializeField] private SwordHitbox swordHitbox;
    [SerializeField] private ShopUpgrades shopUpgrades;

    private void Start()
    {
        if (GameSaveManager.Instance == null)
            return;

        GameSaveData datos = GameSaveManager.Instance.saveData;

        playerHealth.CargarDatos(
            datos.maxHealth,
            datos.currentHealth
        );

        swordHitbox.CargarDano(datos.swordDamage);

        shopUpgrades.CargarMejoras(
            datos.healthUpgrades,
            datos.damageUpgrades
        );
    }
}
