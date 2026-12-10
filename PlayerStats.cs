using System;
using System.Numerics;

namespace MohawkGame2D
{
    public static class PlayerStats
    {
        private static Vector2 startPosition = new Vector2(Window.Width/2, Window.Height * 0.75f);
        private static float barHeight = 10;
        private static float barWidth = 75;
        private static float barOffset = 15;
        //
        
        private static void DrawBar(int order, Color color, float value)
        {
            Draw.FillColor = color;
            Draw.Rectangle(
                startPosition.X - barWidth/2,
                startPosition.Y + (order * barOffset),
                barWidth * value,
                barHeight
                );
        }

        public static void Update()
        {
            // HEALTH
            float healthValue = (float)PlayerController.health / PlayerController.MAX_HEALTH;
            DrawBar(
                1,
                new Color(71, 180, 68, 200),
                healthValue
                );

            // SPEED
            DrawBar(
                2,
                new Color(244, 132, 34, 200),
                PlayerController.playerSpeed / PlayerController.MAX_SPEED
                );

            // SHIELD
            DrawBar(
                3,
                new Color(56, 97, 177, 200),
                1 - (PlayerController.shieldCooldown / PlayerController.SHIELD_COOLDOWN_TIME)
                );

             // ABILITY
            DrawBar(
                4,
                new Color (251, 182, 65, 200),
                1 - (PlayerController.abilityDelay / PlayerController.ABILITY_TIME)
                );

            // WARP
            DrawBar(
                5,
                new Color(153, 37, 24, 200),
                1 - (PlayerController.warpCooldown / PlayerController.WARP_COOLDOWN_TIME)
                );
        }

    }
}
