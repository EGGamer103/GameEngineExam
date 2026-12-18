using System;
using UnityEngine;

public class ScoreManager : Singleton<ScoreManager>
{
    public int currentScore { get; private set; }

    public event Action<int> onScoreChanged;

    public void AddPoints(int amount)
    {
        currentScore += amount;
        onScoreChanged?.Invoke(currentScore);
    }
    public void ResetScore()
    {
        currentScore = 0;
        onScoreChanged?.Invoke(currentScore);
    }
}
