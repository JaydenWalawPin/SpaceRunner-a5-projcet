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

            AsteroidManager.SpawnAsteroid();
            EnemyManager.SpawnEnemy();
            AudioManager.LoadSounds();
            AudioManager.PlayMusic("BattleMusic");
        }

        public void Update()
        {
            // CLEAR BACKGROUND
            Window.ClearBackground(backgroundColor);
            DrawStarfield();

            // SCRIPT UPDATE
            AsteroidManager.Update();
            EnemyManager.Update();
            PlayerController.Update();
            LaserManager.Update();
            SpriteManager.Update();
            WorldPositionManager.Update();
            PlayerStats.Update();
            Scoreboard.DrawScoreboard();

            //// PLAYER TEST /////
            if ((Input.IsKeyboardKeyDown(KeyboardKey.Space) || Input.IsMouseButtonDown(MouseButton.Left)) && PlayerController.firerate <= 0)
            {
                PlayerController.firerate = PlayerController.FIRERATE;
                LaserManager.SpawnLaser(
                    WorldPositionManager.GetWorldPosition(PlayerController.PLAYER_CENTER),
                    WorldPositionManager.GetWorldPosition(Input.GetMousePosition()),
                    "player",
                    "laser"
                    );
            }
            PlayerController.firerate -= Time.DeltaTime;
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
            // SCOREBOARD
            
            

            //////////////
            // EAXMPLES //
            //////////////
            //Draw.SetFillColor(255, 0, 0);
            //Vector2 objectPosition = new Vector2(300, 300);
            //Draw.Circle(WorldPositionManager.GetScreenPosition(objectPosition), 20);

        //    Draw.SetFillColor(previousFillColor);
        //    Draw.SetLineColor(previousLineColor);
        }
        //    Draw.SetFillColor(new Color(255, 0, 255));
        //    Draw.Circle(WorldPositionManager.GetScreenPosition(Vector2.Zero), 20);

        private static float WrapCoordinate(float coordinate, float dimension)
        {
            return (coordinate % dimension + dimension) % dimension;
            Draw.SetFillColor(255, 255, 0);
            Vector2 object2Position = new Vector2(PlayerController.PLAYER_CENTER.X, PlayerController.PLAYER_CENTER.Y);
            Draw.Circle(WorldPositionManager.GetScreenPosition(object2Position), 20);

            //Graphics.Rotation = 0;
            //Graphics.DrawSubset(
            //  SpriteManager.testSpriteSheet,
            //  WorldPositionManager.GetScreenPosition(object2Position),
            //  SpriteManager.asteroidPos,
            //  SpriteManager.asteroidSize,
            //  SpriteManager.asteroidRotation
            // 

        }

    }

}
