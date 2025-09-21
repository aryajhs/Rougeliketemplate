using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public int level = 1;
    public int exp = 0;
    public int expToNextLevel = 10;
    public int killCount = 0;

    public void AddKill(int expGain)
    {
        killCount++;
        AddExp(expGain);
    }

    public void AddExp(int amount)
    {
        exp += amount;
        if (exp >= expToNextLevel)
        {
            LevelUp();
        }
    }

    void LevelUp()
    {
        level++;
        exp = exp - expToNextLevel;
        expToNextLevel = Mathf.RoundToInt(expToNextLevel * 1.5f); // Increase requirement
        // Optionally: Add level up effects here
    }
}
