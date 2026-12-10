using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;

namespace MohawkGame2D
{
    internal static class LaserManager
    {
        // LIST
        public static List<Laser> lasers = new List<Laser>();

        // CREATE A NEW PROJECTILE
        public static void Create(Vector2 spawnPosition, Vector2 goalPosition, string team, string laserType)
        {
            Laser laser = new Laser();
            laser.New(spawnPosition, goalPosition, team, laserType);
            lasers.Add(laser);
        }

        // SPAWN PROJECTILE
        public static void SpawnLaser(Vector2 spawnPosition, Vector2 goalPosition, string team, string laserType)
        {
            Create(spawnPosition, goalPosition, team, laserType);
        }


        public static void Update()
        {
            foreach (Laser laser in lasers.ToList())
            {
                laser.Update();
                // Remove the projectile if it's not alive
                if (!laser.alive)
                {
                    lasers.Remove(laser);
                }
            }
        }

    }
}
