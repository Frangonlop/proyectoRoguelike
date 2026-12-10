
using UnityEngine;
using TMPro;

public class HistoricalRecordUI : MonoBehaviour
{
    [SerializeField] private TMP_Text recordText;

    private void Start()
    {
        if (SettingsManager.Instance == null)
            return;

        int record = SettingsManager.Instance.HistoricalEnemyRecord;

        recordText.text = "RÉCORD: " + record + " ENEMIGOS";
    }
}
