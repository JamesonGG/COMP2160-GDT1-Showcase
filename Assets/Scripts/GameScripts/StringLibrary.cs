using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StringLibrary : MonoBehaviour
{
    private Dictionary<string, string> stringLib;
    private void Start()
    {
        InitLib();
    }

    private void InitLib()
    {
        stringLib = new Dictionary<string, string>()
        {
            { "HealthStr", "HEALTH:" },
            { "ScoreStr", "SCORE:" },
            { "HighScoreStr", "Highscore:" },
            { "UIHighScoreStr", "HIGHSCORE:" }
        };
    }

    public string GetText(string key) => stringLib[key];
}
