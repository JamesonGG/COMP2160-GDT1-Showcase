using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private float score;
    public float Score
    {
        get { return score; }
        set { score = value; }
    }
    private float highScore;
    public float HighScore
    {
        get { return highScore; }
        set { highScore = value; }
    }

    public float AddScore(float points)
    {
        score += points;
        highScore = score > highScore ? score : highScore;
        return score;
    }


}
