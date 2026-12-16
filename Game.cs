using System;
using System.Numerics;
using System.Threading;

namespace MohawkGame2D
{

    public class Game
    {
        // SETTINGS
        public Color backgroundColor = new Color(0, 0, 0);

        public void Setup()
        {
            // GAME SETUP
            Window.SetTitle("Space Runner");
            Window.SetSize(700, 1000);
            Window.ClearBackground(backgroundColor);

            // SCRIPT SETUP
            
            SpriteManager.Setup();
            PlayerController.Setup();

            AsteroidManager.SpawnAsteroid();
            EnemyManager.SpawnEnemy();
            AudioManager.LoadSounds();
            AudioManager.PlayMusic("BattleMusic");
        }

        public void Update()
        {
            // CLEAR BACKGROUND
            Window.ClearBackground(backgroundColor);

            // SCRIPT UPDATE
            AsteroidManager.Update();
            EnemyManager.Update();
            PlayerController.Update();
            WorldPositionManager.Update();
            LaserManager.Update();
            SpriteManager.Update();
            PlayerStats.Update();

            // SCOREBOARD
            Scoreboard.DrawScoreboard();

            //////////////
            // EAXMPLES //
            //////////////
            //Draw.SetFillColor(255, 0, 0);
            //Vector2 objectPosition = new Vector2(300, 300);
            //Draw.Circle(WorldPositionManager.GetScreenPosition(objectPosition), 20);

            //Draw.SetFillColor(255, 0, 255);
            //Draw.Circle(WorldPositionManager.GetScreenPosition(Vector2.Zero), 20);

            //Draw.SetFillColor(255, 255, 0);
            //Vector2 object2Position = new Vector2(PlayerController.PLAYER_CENTER.X, PlayerController.PLAYER_CENTER.Y);
            //Draw.Circle(WorldPositionManager.GetScreenPosition(object2Position), 20);

            //Graphics.Rotation = 0;
            //Graphics.DrawSubset(
            //  SpriteManager.testSpriteSheet,
            //  WorldPositionManager.GetScreenPosition(object2Position),
            //  SpriteManager.asteroidPos,
            //  SpriteManager.asteroidSize,
            //  SpriteManager.asteroidRotation
            // );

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
    }

}
