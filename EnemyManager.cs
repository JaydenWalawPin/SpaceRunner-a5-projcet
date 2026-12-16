using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using Raylib_cs;

namespace MohawkGame2D
{
    internal static class EnemyManager
    {
        // SETTINGS
        private const int SPAWN_MARGIN = 100;
        // VARIABLES
        public static int enemiesRemaining = 0;
        public static int enemiesKilled = 0;

        public static int enemiesPerWave = 1;
        public static int wave = 1;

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
            // UPDATE ENEMIES
            foreach (Enemy enemy in enemies.ToList())
            {
                enemy.Update();
                // Remove the enemy if it's not alive
                if (!enemy.alive)
                {
                    enemies.Remove(enemy);
                    if (PlayerController.health > 0)
                    {
                        enemiesKilled++;
                        enemiesRemaining--;
                        Scoreboard.currentScore += 10;
                    }
                }
            }

            // UPDATE WAVE
 
            if (enemiesRemaining <= 0 && PlayerController.health > 0)
            {
                wave++;
                enemiesPerWave++;
                for (int i = 0; i < enemiesPerWave; i++)
                {
                    SpawnEnemy();
                }
            }
        }

        // CLEAR ALL ENEMIES
        public static void ClearEnemies()
        {
            // RESET STATS
            enemiesRemaining = 0;
            wave = 0;
            enemiesKilled = 0;
            enemiesPerWave = 0;

            // KILL ALL ENEMIES
            foreach (Enemy enemy in enemies.ToList())
            {
                enemy.health = 0;
            }
        }

        // GET SPAWN LOCATION FOR ENEMY
        public static Vector2 GetRandomSpawnPosition()
        {
            Vector2 spawnPosition = Vector2.Zero;

            int xCoordinate = Random.Integer(-SPAWN_MARGIN, Window.Width + SPAWN_MARGIN);
            int yCoordinate = Random.Integer(Window.Height + SPAWN_MARGIN/2, Window.Height + SPAWN_MARGIN);

            spawnPosition.X = xCoordinate;
            spawnPosition.Y = yCoordinate;

            spawnPosition = WorldPositionManager.playerWorldPosition - spawnPosition;

            return spawnPosition;
        }

    }
}
