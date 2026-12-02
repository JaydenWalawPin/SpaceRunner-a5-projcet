using System;
using System.Numerics;

namespace MohawkGame2D
{
    internal class Scoreboard
    {
        public static void DrawScoreboard()
        {
            // Get the player's vertical world position
            float playerY = WorldPositionManager.playerWorldPosition.Y;

            // Display the player's position
            Text.Color = Color.White;
            Text.Size = 25;

            Text.Draw("Score: " + playerY, new Vector2(20, 20));
        }
    }
}