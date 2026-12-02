using System;
using UnityEngine;

public class GameManger : MonoBehaviour
{
    public static GameManger Instance;

    [SerializeField] private int currentEXP = 0;
    public int CurrentEXP => currentEXP;

    public event Action<int> OnExpChanged;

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
    public void GainExperience(int amount)
    {
        if (amount <= 0) return;
        currentEXP += amount;
        Debug.Log($"You Get {amount} EXP : {currentEXP} ");

        OnExpChanged?.Invoke(CurrentEXP);
    }
    public void LoseExperience(int amount)
    {
        if (amount <= 0) return;
        currentEXP -= amount;
        Debug.Log($"You Lost {amount} EXP : {currentEXP} ");

        OnExpChanged?.Invoke(currentEXP);
    }
    public void SetExperience(int amount)
    {
        currentEXP = Mathf.Max(0, amount);
        OnExpChanged?.Invoke(currentEXP);
    }
}
