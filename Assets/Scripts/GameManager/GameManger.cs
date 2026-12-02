
using System;
using UnityEngine;

public class GameManger : MonoBehaviour
{
    public static GameManger Instance;

    [Header("EXP & Level")]
    [SerializeField] private int level = 1;
    [SerializeField] private int currentEXP = 0;
    [SerializeField] private int expToNextLevel = 100;
    [SerializeField] private int expIncreasePerLevel = 50;

    public int CurrentEXP => currentEXP;
    public int Level => level;
    public int EXPToNextLevel => expToNextLevel;

    public event Action<int> OnExpChanged;
    public event Action<int> OnLevelChanged;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    // =========================
    // Gain EXP
    // =========================

    public void GainExperience(int amount)
    {
        if (amount <= 0)
            return;

        currentEXP += amount;

        Debug.Log($"You Get {amount} EXP : {currentEXP}");

        // Level Up
        while (currentEXP >= expToNextLevel)
        {
            currentEXP -= expToNextLevel;

            level++;

            expToNextLevel += expIncreasePerLevel;

            Debug.Log($"LEVEL UP! Now Level {level}");

            OnLevelChanged?.Invoke(level);
        }

        OnExpChanged?.Invoke(currentEXP);
    }

    // =========================
    // Lose EXP
    // =========================

    public void LoseExperience(int amount)
    {
        if (amount <= 0)
            return;

        currentEXP -= amount;

        if (currentEXP < 0)
            currentEXP = 0;

        Debug.Log($"You Lost {amount} EXP : {currentEXP}");

        OnExpChanged?.Invoke(currentEXP);
    }

    // =========================
    // Set EXP
    // =========================

    public void SetExperience(int amount)
    {
        currentEXP = amount;

        if (currentEXP < 0)
            currentEXP = 0;

        // ถ้า EXP ถึงเป้าหมาย ให้ Level Up
        while (currentEXP >= expToNextLevel)
        {
            currentEXP -= expToNextLevel;

            level++;

            expToNextLevel += expIncreasePerLevel;

            Debug.Log($"LEVEL UP! Now Level {level}");

            OnLevelChanged?.Invoke(level);
        }

        OnExpChanged?.Invoke(currentEXP);
    }
}
