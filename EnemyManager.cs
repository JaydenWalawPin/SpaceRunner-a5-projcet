using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;

namespace MohawkGame2D
{
    internal static class EnemyManager
    {
        // SETTINGS
        private const int SPAWN_MARGIN = 5;
        // VARIABLES
        public static int enemiesRemaining = 0;
        public static int enemiesKilled = 0;
        // LIST
        public static List<Enemy> enemies = new List<Enemy>();

        // CREATE A NEW ENEMY
        public static void Create()
        {
            Enemy enemy = new Enemy();
            enemy.New(GetRandomSpawnPosition());
            enemies.Add(enemy);
            enemiesRemaining++;
        }

        // SPAWN ENEMY
        public static void SpawnEnemy()
        {
            Create();
        }

        public static void Update()
        {
            foreach (Enemy enemy in enemies.ToList())
            {
                enemy.Update();
                // Remove the enemy if it's not alive
                if (!enemy.alive)
                {
                    enemies.Remove(enemy);
                    enemiesKilled++;
                    enemiesRemaining--;
                }
            }
        }

        // GET SPAWN LOCATION FOR ENEMY
        public static Vector2 GetRandomSpawnPosition()
        {
            Vector2 spawnPosition = Vector2.Zero;

            int xVal = Random.CoinFlip() == true ? 1 : -1;
            int yVal = Random.CoinFlip() == true ? 1 : -1;

            int xCoordinate = Random.Integer(0, Window.Width);
            int yCoordinate = Random.Integer(0, Window.Height / 3);

            spawnPosition.X = (xCoordinate * xVal) - SPAWN_MARGIN;
            spawnPosition.Y = (yCoordinate * yVal) - (SPAWN_MARGIN * yVal);

            return spawnPosition;
        }

    }
}
