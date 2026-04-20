using UnityEngine;
using UnityEngine.UI;

public class LivesManager : MonoBehaviour
{
    public static LivesManager instance;

    public int maxLives = 3;
    public int currentLives;

    public Image[] heartImages;

    public Sprite fullHeart;
    public Sprite emptyHeart;

    public GameOverMenu gameOverMenu;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        currentLives = maxLives;
        UpdateHearts();
    }

    public void LoseLife()
    {
        if (currentLives <= 0) return;

        currentLives--;
        UpdateHearts();

        if (currentLives <= 0)
        {
            GameOver();
        }
    }

    void UpdateHearts()
    {
        for (int i = 0; i < heartImages.Length; i++)
        {
            if (i < currentLives)
                heartImages[i].sprite = fullHeart;
            else
                heartImages[i].sprite = emptyHeart;
        }
    }

    void GameOver()
    {
        if (gameOverMenu != null)
        {
            gameOverMenu.ShowGameOver();
        }
        else
        {
            Debug.Log("Game Over");
            Time.timeScale = 0f;
        }
    }
}