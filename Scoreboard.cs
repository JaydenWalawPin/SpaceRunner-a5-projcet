using System;
using System.Numerics;

namespace MohawkGame2D
{
    internal class Scoreboard
    {
        // VARIABLES
        public static int highestScore = 0;
        public static int currentScore = 0;

        public static void DrawScoreboard()
        {
            // CALCULATE SCORE
            float playerY = -WorldPositionManager.playerWorldPosition.Y;
            int score = (int)(playerY / 10);

            // UPDATE HIGHEST SCORE
            if (score > currentScore)
            {
                currentScore = score;
            }
            if (score > highestScore)
            {
                highestScore = score;
            }

            // DISPLAY SCOREBOARD
            DrawScoreText("Score: " + currentScore.ToString("N0"), 30, new Vector2(20, 20));

            DrawScoreText("Enemies Killed: " + EnemyManager.enemiesKilled, 20, new Vector2(20, 65));

            DrawScoreText("Enemies Remaining: " + EnemyManager.enemiesRemaining, 20, new Vector2(20, 95));

            DrawScoreText("High Score: " + highestScore, 20, new Vector2(20, 125));

        }

        // DRAW TEXT WITH SHADOW
        static void DrawScoreText(string text, int size, Vector2 position)
        {
            Text.Size = size;

            Text.Color = Color.Black;
            Text.Draw(text, position + new Vector2(2, 2));

            Text.Color = Color.White;
            Text.Draw(text, position);
        }
    }
}