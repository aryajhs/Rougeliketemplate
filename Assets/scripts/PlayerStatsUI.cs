using UnityEngine;
using UnityEngine.UI;

public class PlayerStatsUI : MonoBehaviour
{
    public PlayerStats playerStats;
    public Text killCountText;
    public Text expText;
    public Text levelText;

    void Update()
    {
        if (playerStats != null)
        {
            killCountText.text = "Kills: " + playerStats.killCount;
            expText.text = "EXP: " + playerStats.exp + "/" + playerStats.expToNextLevel;
            levelText.text = "Level: " + playerStats.level;
        }
    }
}
