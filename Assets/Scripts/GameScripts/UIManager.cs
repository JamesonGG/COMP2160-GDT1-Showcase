using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    private PlayerData playerData;
    private TMP_Text healthText;
    private GameObject deathScreen;
    private TMP_Text scoreText;
    private TMP_Text highscoreText;
    private int highscoreValue = 0;
    private const string healthStr = "HEALTH: ";
    private const string scoreStr = "SCORE: ";
    private const string highscoreStr = "HIGHSCORE: ";

    void Start()
    {
        playerData = GameObject.Find("Player").GetComponent<PlayerData>();
        healthText = GameObject.Find("HealthText").GetComponent<TMP_Text>();
        scoreText = GameObject.Find("ScoreText").GetComponent<TMP_Text>();
        highscoreText = GameObject.Find("HighscoreText").GetComponent<TMP_Text>();
        deathScreen = GameObject.Find("DeathPanel");
        deathScreen.SetActive(false);
        highscoreValue = PlayerPrefs.GetInt("Highscore", 0);

    }

    void Update()
    {
        healthText.text = string.Format($"{healthStr} {playerData.PlayerHealth}");
        scoreText.text = string.Format($"{scoreStr} {playerData.Score}");
        if (playerData.Score > highscoreValue)
        {
            highscoreValue = playerData.Score;
            PlayerPrefs.SetInt("Highscore", highscoreValue);
        }
        highscoreText.text = string.Format($"{highscoreStr} {highscoreValue}");
        OnDeath();
    }

    void OnDeath()
    {
        if (playerData.PlayerHealth <= 0)
        {
            playerData.Highscore = playerData.Score;
            PlayerPrefs.SetInt("Highscore", playerData.Highscore);
            deathScreen.SetActive(true);
        }
    }

    public void Restart() => SceneManager.LoadScene("MainScene");
}
