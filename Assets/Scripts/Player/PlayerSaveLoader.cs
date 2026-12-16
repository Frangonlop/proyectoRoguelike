
using UnityEngine;
using UnityEngine.SceneManagement;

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

        GameSaveData datos =
            GameSaveManager.Instance.saveData;

        string escenaActual =
            SceneManager.GetActiveScene().name;

        // Detectar si entramos en una escena diferente
        bool escenaNueva =
            string.IsNullOrEmpty(datos.currentScene) ||
            datos.currentScene != escenaActual;

        // Recuperar vida
        if (playerHealth != null)
        {
            playerHealth.CargarDatos(
                datos.maxHealth,
                datos.currentHealth
            );
        }

        // Recuperar monedas
        if (playerCoins != null)
        {
            playerCoins.CargarMonedas(datos.coins);
        }

        // Recuperar daño
        if (swordHitbox != null)
        {
            swordHitbox.CargarDano(datos.swordDamage);
        }

        // Recuperar mejoras
        if (shopUpgrades != null)
        {
            shopUpgrades.CargarMejoras(
                datos.healthUpgrades,
                datos.damageUpgrades,
                datos.speedUpgrades
            );
        }

        // Recuperar posición si continuamos en la misma escena
        if (!escenaNueva)
        {
            transform.position = new Vector3(
                datos.playerPositionX,
                datos.playerPositionY,
                transform.position.z
            );
        }

        // Crear punto de control al entrar en una escena nueva
        if (escenaNueva)
        {
            GameSaveManager.Instance.CrearPuntoControl(
                transform,
                playerHealth,
                playerCoins,
                swordHitbox
            );
        }
    }
}
