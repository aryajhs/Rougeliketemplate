using UnityEngine;
using System.Collections.Generic;
using TMPro;
using System.Collections;

public class WaveManager : MonoBehaviour
{
    public EnemySpawner spawner;
    public TMP_Text waveText;
    public GameObject powerUpPanel;
    public PowerUpButton[] powerUpButtons;
    public int currentWave = 1;
    public int baseEnemyCount = 100;
    public float waveDelay = 1f;
    public int killsPerWave = 100;
    private PlayerStats playerStats;
    private bool waitingForWave = false;

    void Start()
    {
        playerStats = FindFirstObjectByType<PlayerStats>();
        ShowWaveText();
    }

    void Update()
    {
        if (playerStats != null && !waitingForWave && playerStats.killCount > 0 && playerStats.killCount % killsPerWave == 0)
        {
            waitingForWave = true;
            StartCoroutine(StartNextWave());
        }
    }

    IEnumerator StartNextWave()
    {
    ShowWaveText();
    AudioManager.Instance?.PlayWaveChange();
    yield return new WaitForSeconds(waveDelay);
    PauseGame(true);
    ShowPowerUpChoices();
    }

    public void OnPowerUpSelected(int index)
    {
    powerUpButtons[index].ApplyPowerUp();
    AudioManager.Instance?.PlayLevelUp();
    PauseGame(false);
    currentWave++;
    spawner.SpawnWave(baseEnemyCount + (currentWave - 1) * 10);
    waitingForWave = false;
    ShowWaveText();
    }

    void ShowWaveText()
    {
        waveText.text = "Wave " + currentWave;
        waveText.gameObject.SetActive(true);
        Invoke("HideWaveText", waveDelay);
    }

    void HideWaveText()
    {
        waveText.gameObject.SetActive(false);
    }

    void PauseGame(bool pause)
    {
        Time.timeScale = pause ? 0 : 1;
        powerUpPanel.SetActive(pause);
    }

    void ShowPowerUpChoices()
    {
        // Select 3 unique power-ups
        var allTypes = new List<PowerUpButton.PowerUpType>((PowerUpButton.PowerUpType[])System.Enum.GetValues(typeof(PowerUpButton.PowerUpType)));
        var selectedTypes = new List<PowerUpButton.PowerUpType>();
        for (int i = 0; i < powerUpButtons.Length; i++)
        {
            int idx = Random.Range(0, allTypes.Count);
            selectedTypes.Add(allTypes[idx]);
            powerUpButtons[i].SetPowerUp(allTypes[idx]);
            allTypes.RemoveAt(idx);
        }
    }
}