using System;
using System.Linq;
using System.Numerics;
using System.Text;

namespace MohawkGame2D
{
    internal class WorldPositionManager
    {
        // VARIABLES
        public static Vector2 playerScreenPosition = PlayerController.PLAYER_CENTER;
        public static Vector2 playerWorldPosition = Vector2.Zero;

        // UPDATE

        // UPDATE PLAYER'S POSITION
        public static void Update()
        {
            // UPDATE PLAYER POSITION
            float radians = PlayerController.playerRotation * (MathF.PI / 180f);

            Vector2 velocity = new Vector2(
                -MathF.Sin(radians) * PlayerController.playerSpeed,
                MathF.Cos(radians) * PlayerController.playerSpeed
            );
            playerWorldPosition += velocity * Time.DeltaTime;

            // ENEMY POSITION UPDATE
            foreach (Enemy enemy in EnemyManager.enemies.ToList())
            {
                float enemyRadians = enemy.rotation * (MathF.PI / 180f);

                Vector2 enemyVelocity = new Vector2(
                    MathF.Sin(enemyRadians) * enemy.speed,
                    -MathF.Cos(enemyRadians) * enemy.speed
                );
                enemy.screenPosition += enemyVelocity * Time.DeltaTime;
                enemy.worldPosition = GetWorldPosition(enemy.screenPosition);
            }

            // // DEBUG // //
            //Text.Color = Color.Green;
            //Text.Size = 15;
            //Text.Draw($"Player World Position: {Math.Round(playerWorldPosition.X)}, {Math.Round(playerWorldPosition.Y)}", new Vector2(10, 10));
            //Text.Draw($"Player Rotation: {PlayerController.playerRotation}", new Vector2(10, 25));
            //Text.Draw($"Player Speed: {PlayerController.playerSpeed}", new Vector2(10, 40));
            //Text.Draw($"Player Screen Position: {PlayerController.PLAYER_CENTER}", new Vector2(10, 55));
        }

        //--------------------//
        // CALLBACK FUNCTIONS // 
        //--------------------//

        // Screen -> World
        public static Vector2 GetWorldPosition(Vector2 screenPosition)
        {
            return playerWorldPosition + (Vector2.Zero + screenPosition);
            //screenPosition - (Window.Size / 2f) + playerWorldPosition; //
        }

        // World -> Screen
        public static Vector2 GetScreenPosition(Vector2 worldPosition)
        {
            return PlayerController.PLAYER_CENTER + (worldPosition - playerWorldPosition);
            //worldPosition - playerWorldPosition + (Window.Size / 2f); //
        }
    }
}
