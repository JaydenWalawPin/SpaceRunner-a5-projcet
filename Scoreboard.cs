using System;
using System.Numerics;

namespace MohawkGame2D
{
    internal class Scoreboard
    {
        // VARIABLES
        public static int highestScore = 0;

        public static void DrawScoreboard()
        {
            // CALCULATE SCORE
            float playerY = WorldPositionManager.playerWorldPosition.Y;
            int score = (int)(playerY / 10);

            // UPDATE HIGHEST SCORE
            if (score > highestScore)
            {
                highestScore = score;
            }

            // DISPLAY SCORE
            Text.Color = Color.White;
            Text.Size = 25;
            Text.Draw("Score: " + highestScore.ToString("N0"), new Vector2(20, 20));

            // DISPLAY ENEMIES KILLED
            Text.Size = 20;
            Text.Draw("Enemies Killed: " + EnemyManager.enemiesKilled, new Vector2(20, 55));

            // DISPLAY ENEMIES REMAINING
            Text.Draw("Enemies Remaining: " + EnemyManager.enemiesRemaining, new Vector2(20, 80));
        }
    }
}