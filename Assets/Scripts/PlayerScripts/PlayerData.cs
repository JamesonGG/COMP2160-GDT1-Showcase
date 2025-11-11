using UnityEngine;

public class PlayerData : MonoBehaviour
{
    [SerializeField] private int playerHealth = 3;
    public int PlayerHealth
    {
        get { return playerHealth; }
        set { playerHealth = value; }
    }
    private int score = 0;
    public int Score
    {
        get { return score; }
        set { score = value; }
    }
    private int highscore = 0;
    public int Highscore
    {
        get { return highscore; }
        set { highscore = value; }
    }
}
