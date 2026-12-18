using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class ScoreUI : MonoBehaviour
{
    public TMP_Text scoreText;
    public int totalCrystals = 5;
    public GameObject victoryPanel;

    private int collectedCrystals = 0;
    private bool hasWon = false;

    private void OnEnable()
    {
        Collectible.OnCollected += UpdateScore;
    }

    private void OnDisable()
    {
        Collectible.OnCollected -= UpdateScore;
    }

    private void Start()
    {
        Time.timeScale = 1f;
        victoryPanel.SetActive(false);
        RefreshUI();
    }

    private void UpdateScore(Vector3 position)
    {
        if (hasWon) return;

        collectedCrystals++;
        RefreshUI();

        if (collectedCrystals >= totalCrystals)
        {
            hasWon = true;

            AudioManager.Instance?.PlayWin();

            victoryPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    private void RefreshUI()
    {
        scoreText.text =
            $"CRYSTALS: {collectedCrystals} / {totalCrystals}";
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        AudioManager.Instance?.PlayClick();

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name);
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        AudioManager.Instance?.PlayBack();

        SceneManager.LoadScene("MenuScene");
    }
}