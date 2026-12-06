
public class GameManager
{
    private static GameManager instance;

    public static GameManager Instance
    {
        get
        {
            if (instance == null)
                instance = new GameManager();

            return instance;
        }
    }

    public int score;

    public void AddScore(int value)
    {
        score += value;
    }
}

