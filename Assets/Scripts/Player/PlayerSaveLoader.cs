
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

        if (playerHealth != null)
        {
            playerHealth.CargarDatos(
                datos.maxHealth,
                datos.currentHealth
            );
        }

        if (swordHitbox != null)
            swordHitbox.CargarDano(datos.swordDamage);

        if (shopUpgrades != null)
        {
            shopUpgrades.CargarMejoras(
                datos.healthUpgrades,
                datos.damageUpgrades,
                datos.speedUpgrades
            );
        }

        // Recuperar posición del jugador
        if (!string.IsNullOrEmpty(datos.currentScene) &&
            datos.currentScene == UnityEngine.SceneManagement.SceneManager.GetActiveScene().name)
        {
            transform.position = new Vector3(
                datos.playerPositionX,
                datos.playerPositionY,
                transform.position.z
            );
        }
    }
}
