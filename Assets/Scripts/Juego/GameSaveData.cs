
using System;
using UnityEngine;

[Serializable]
public class GameSaveData
{
    [Header("Monedas")]
    public int coins = 0;

    [Header("Vida")]
    public int maxHealth = 100;
    public int currentHealth = 100;
    public int healthUpgrades = 0;

    [Header("Daño")]
    public int swordDamage = 20;
    public int damageUpgrades = 0;

    [Header("Velocidad")]
    public int speedUpgrades = 0;

    [Header("Progreso")]
    public float bestTime = 0f;
    public int unlockedLevel = 1;

    [Header("Continuar partida")]
    public string currentScene = "";
    public float playerPositionX;
    public float playerPositionY;
}
