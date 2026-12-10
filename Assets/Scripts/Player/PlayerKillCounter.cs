
using UnityEngine;

public class PlayerKillCounter : MonoBehaviour
{
    public int EnemiesDefeated { get; private set; }

    public void RegistrarEnemigoDerrotado()
    {
        EnemiesDefeated++;

        Debug.Log("Enemigos derrotados: " + EnemiesDefeated);

        if (SettingsManager.Instance != null)
        {
            SettingsManager.Instance.UpdateHistoricalRecord(
                EnemiesDefeated
            );
        }
    }
}
