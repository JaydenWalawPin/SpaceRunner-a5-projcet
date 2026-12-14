using System;
using System.Numerics;
using System.Threading;

namespace MohawkGame2D
{

    public class Game
    {
        private const int STAR_COUNT = 140;
        private readonly Vector2[] stars = new Vector2[STAR_COUNT];
        private readonly float[] starSizes = new float[STAR_COUNT];
        private readonly int[] starBrightness = new int[STAR_COUNT];
        private readonly System.Random starRandom = new System.Random();

        // SETTINGS
        public Color backgroundColor = new Color(4, 7, 20);

        public void Setup()
        {
            // GAME SETUP
            Window.SetTitle("Space Runner");
            Window.SetSize(700, 1000);
            Window.ClearBackground(backgroundColor);

            // SCRIPT SETUP
            SpriteManager.Setup();
            PlayerController.Setup();

            for (int i = 0; i < STAR_COUNT; i++)
            {
                stars[i] = new Vector2(
                    (float)starRandom.NextDouble() * Window.Width,
                    (float)starRandom.NextDouble() * Window.Height);
                starSizes[i] = 0.7f + (float)starRandom.NextDouble() * 1.3f;
                starBrightness[i] = starRandom.Next(130, 256);
            }

            EnemyManager.SpawnEnemy();

        }

        public void Update()
        {
            // CLEAR BACKGROUND
            Window.ClearBackground(backgroundColor);
            DrawStarfield();

            // SCRIPT UPDATE
            EnemyManager.Update();
            PlayerController.Update();
            WorldPositionManager.Update();
        }

        private void DrawStarfield()
        {
            Color previousFillColor = Draw.FillColor;
            Color previousLineColor = Draw.LineColor;

            float playerRadians = PlayerController.playerRotation * (MathF.PI / 180f);
            Vector2 starfieldVelocity = new Vector2(
                -MathF.Sin(playerRadians),
                MathF.Cos(playerRadians)) * PlayerController.playerSpeed;
            float deltaTime = Time.DeltaTime;

            for (int i = 0; i < STAR_COUNT; i++)
            {
                stars[i] += starfieldVelocity * deltaTime;
                stars[i].X = WrapCoordinate(stars[i].X, Window.Width);
                stars[i].Y = WrapCoordinate(stars[i].Y, Window.Height);

                int brightness = starBrightness[i];
                Draw.SetFillColor(brightness, brightness, Math.Min(brightness + 20, 255));
                Draw.SetLineColor(brightness, brightness, Math.Min(brightness + 20, 255));
                Draw.Circle(stars[i], starSizes[i]);
            }

            Draw.SetFillColor(previousFillColor);
            Draw.SetLineColor(previousLineColor);
        }

        private static float WrapCoordinate(float coordinate, float dimension)
        {
            return (coordinate % dimension + dimension) % dimension;
        }
    }

}
