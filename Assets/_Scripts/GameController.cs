using UnityEngine;

public static class GameController
{
    private static int collectableCount;

    public static bool gameOver
    {
        get { return collectableCount <= 0; }
    }

    public static int score;
    public static float timeElapsed;

    public static void Init()
    {
        collectableCount = 4;
        score = 0;
        timeElapsed = 0f;
    }

    public static void Collect()
    {
        collectableCount--;
        score += 10;
    }

    public static int Remaining()
    {
        return collectableCount;
    }

    public static void HitEnemy()
    {
        score = Mathf.Max(0, score - 10);
    }
}