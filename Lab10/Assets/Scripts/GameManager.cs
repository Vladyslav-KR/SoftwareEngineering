
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// Singleton для керування рахунком гри
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int Score { get; private set; }

    private TMP_Text scoreText;

    private void Awake()
    {
        // Перевірка наявності іншого екземпляра
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        FindScoreText();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;

        if (Instance == this)
            Instance = null;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        FindScoreText();
        UpdateScoreText();
    }

    private void FindScoreText()
    {
        GameObject textObject = GameObject.Find("ScoreText");

        if (textObject != null)
            scoreText = textObject.GetComponent<TMP_Text>();
    }

    public void AddScore(int value)
    {
        Score += value;
        UpdateScoreText();

        Debug.Log("Current score: " + Score);
    }

    public void AddTenPoints()
    {
        AddScore(10);
    }

    public void ResetScore()
    {
        Score = 0;
        UpdateScoreText();

        Debug.Log("Score reset: " + Score);
    }

    private void UpdateScoreText()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + Score;
    }
}


