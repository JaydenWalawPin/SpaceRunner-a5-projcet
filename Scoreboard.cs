using System;
using System.Numerics;

namespace MohawkGame2D
{
    internal class Scoreboard
    {
        public static void DrawScoreboard()
        {
            Text.Color = Color.White;
            Text.Size = 25;

            Text.Draw("Score: 0", new Vector2(20, 20));
        }
    }
}