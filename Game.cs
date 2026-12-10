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

            EnemyManager.SpawnEnemy();
            AsteroidManager.SpawnAsteroid();

        }

        public void Update()
        {
            // CLEAR BACKGROUND
            Window.ClearBackground(backgroundColor);

            // SCRIPT UPDATE
            EnemyManager.Update();
            PlayerController.Update();
            WorldPositionManager.Update();
            AsteroidManager.Update();

            //////////////
            // EAXMPLES //
            //////////////
            Draw.SetFillColor(255, 0, 0);
            Vector2 objectPosition = new Vector2(300, 300);
            Draw.Circle(WorldPositionManager.GetWorldPosition(objectPosition), 20);

            Draw.SetFillColor(255, 0, 255);
            Draw.Circle(WorldPositionManager.GetWorldPosition(Vector2.Zero), 20);

            Draw.SetFillColor(255, 255, 0);
            Vector2 object2Position = new Vector2(PlayerController.PLAYER_CENTER.X, PlayerController.PLAYER_CENTER.Y);
            Draw.Circle(WorldPositionManager.GetWorldPosition(object2Position), 20);


            // SCOREBOARD
            Scoreboard.DrawScoreboard();
        }
    }

}
