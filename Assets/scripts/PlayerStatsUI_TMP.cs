using UnityEngine;
using TMPro;

public class PlayerStatsUI_TMP : MonoBehaviour
{
    public PlayerStats playerStats;
    public TMP_Text killCountText;
    public TMP_Text expText;
    public TMP_Text levelText;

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
